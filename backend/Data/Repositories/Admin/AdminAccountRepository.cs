using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechForum.Api.Constants;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed class AdminAccountRepository : IAdminAccountRepository
{
    private readonly TechForumDbContext dbContext;
    private readonly UserManager<ApplicationUser> userManager;

    public AdminAccountRepository(TechForumDbContext dbContext, UserManager<ApplicationUser> userManager)
    {
        this.dbContext = dbContext;
        this.userManager = userManager;
    }

    public async Task<AdminAccountPage> GetPageAsync(
        AdminAccountFilter filter,
        DateTimeOffset now,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var (keyword, isLocked, isAdministrator) = (filter.Keyword, filter.IsLocked, filter.IsAdministrator);
        var query = dbContext.Users.AsNoTracking();
        if (filter.UnverifiedOnly)
        {
            query = query.Where(user => !user.EmailConfirmed);
        }
        if (filter.MutedOnly)
        {
            query = query.Where(user => dbContext.Punishments.Any(item =>
                item.UserId == user.Id && item.ActionType == PunishmentType.Mute &&
                item.EndedAtUtc == null && (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now)));
        }
        if (isLocked.HasValue)
        {
            query = isLocked.Value
                ? query.Where(user => user.LockoutEnd != null && user.LockoutEnd > now)
                : query.Where(user => user.LockoutEnd == null || user.LockoutEnd <= now);
        }
        if (isAdministrator.HasValue)
        {
            query = query.Where(user => dbContext.UserRoles.Any(userRole =>
                userRole.UserId == user.Id && dbContext.Roles.Any(role =>
                    role.Id == userRole.RoleId && role.Name == RoleNames.Administrator)) == isAdministrator.Value);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalized = keyword.Trim();
            query = query.Where(user =>
                user.DisplayName.Contains(normalized) ||
                (user.Email != null && user.Email.Contains(normalized)));
        }

        var totalItems = await query.CountAsync(cancellationToken);
        // Mới tham gia trước: tài khoản lập ra để phá thường là tài khoản mới.
        var items = await Project(query
                .OrderByDescending(user => user.CreatedAtUtc)
                .ThenBy(user => user.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize), now)
            .ToListAsync(cancellationToken);
        return new AdminAccountPage(items, totalItems);
    }

    public Task<AdminAccountData?> GetDataAsync(string id, DateTimeOffset now, CancellationToken cancellationToken)
    {
        return Project(dbContext.Users.AsNoTracking().Where(user => user.Id == id), now).SingleOrDefaultAsync(cancellationToken);
    }

    private IQueryable<AdminAccountData> Project(IQueryable<ApplicationUser> users, DateTimeOffset now)
    {
        return users.Select(user => new AdminAccountData(
            user,
            dbContext.UserRoles.Any(role =>
                role.UserId == user.Id && dbContext.Roles.Any(identityRole =>
                    identityRole.Id == role.RoleId && identityRole.Name == RoleNames.Administrator)),
            dbContext.Topics.Count(topic => topic.AuthorId == user.Id && !topic.IsDeleted),
            dbContext.Answers.Count(answer => answer.AuthorId == user.Id && !answer.IsDeleted),
            dbContext.ContentReports
                .Where(report => report.Status == ReportStatus.Accepted &&
                    ((report.Topic != null && report.Topic.AuthorId == user.Id) ||
                     (report.Answer != null && report.Answer.AuthorId == user.Id)))
                .Select(report => report.TopicId ?? report.AnswerId)
                .Distinct()
                .Count(),
            dbContext.Punishments
                .Where(item => item.UserId == user.Id && item.ActionType == PunishmentType.Mute &&
                    item.EndedAtUtc == null && (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now))
                .OrderByDescending(item => item.CreatedAtUtc)
                .FirstOrDefault()));
    }

    public Task<int> CountAdministratorsAsync(CancellationToken cancellationToken)
    {
        return dbContext.UserRoles.CountAsync(userRole => dbContext.Roles.Any(role =>
            role.Id == userRole.RoleId && role.Name == RoleNames.Administrator), cancellationToken);
    }

    public async Task<IdentityResult> SetAdministratorAsync(ApplicationUser user, bool isAdministrator,
        AdminAuditLog auditLog, Notification notification, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var result = isAdministrator
            ? await userManager.AddToRoleAsync(user, RoleNames.Administrator)
            : await userManager.RemoveFromRoleAsync(user, RoleNames.Administrator);
        if (!result.Succeeded)
        {
            return result;
        }
        result = await userManager.UpdateSecurityStampAsync(user);
        if (!result.Succeeded)
        {
            return result;
        }
        dbContext.AdminAuditLogs.Add(auditLog);
        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public Task<ApplicationUser?> GetByIdAsync(string id) => userManager.FindByIdAsync(id);

    public Task<bool> IsAdministratorAsync(ApplicationUser user)
    {
        return userManager.IsInRoleAsync(user, RoleNames.Administrator);
    }

    public async Task<IdentityResult> SetLockedAsync(ApplicationUser user, bool isLocked, DateTimeOffset? lockoutEndUtc,
        string? reason, AdminAuditLog auditLog, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        user.LockReason = isLocked ? reason : null;
        var result = await userManager.SetLockoutEndDateAsync(
            user,
            isLocked ? lockoutEndUtc ?? DateTimeOffset.MaxValue : null);
        if (!result.Succeeded)
        {
            return result;
        }
        if (!isLocked)
        {
            result = await userManager.ResetAccessFailedCountAsync(user);
            if (!result.Succeeded)
            {
                return result;
            }
        }
        else
        {
            // Tài khoản bị khóa không được lấy access token mới bằng refresh token cũ.
            await dbContext.RefreshTokens
                .Where(token => token.UserId == user.Id && token.RevokedAtUtc == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(token => token.RevokedAtUtc, auditLog.CreatedAtUtc),
                    cancellationToken);
        }
        await RecordPunishmentAsync(PunishmentType.Ban, isLocked, lockoutEndUtc, auditLog, cancellationToken);
        dbContext.AdminAuditLogs.Add(auditLog);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task SetMutedAsync(bool isMuted, DateTimeOffset? expiresAtUtc, AdminAuditLog auditLog, Notification notification,
        CancellationToken cancellationToken)
    {
        await RecordPunishmentAsync(PunishmentType.Mute, isMuted, expiresAtUtc, auditLog, cancellationToken);
        dbContext.AdminAuditLogs.Add(auditLog);
        dbContext.Notifications.Add(notification);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    // Kết thúc hình phạt cùng loại còn hiệu lực, rồi thêm hình phạt mới nếu đang phạt.
    private async Task RecordPunishmentAsync(PunishmentType type, bool isPunished, DateTimeOffset? expiresAtUtc,
        AdminAuditLog auditLog, CancellationToken cancellationToken)
    {
        var now = auditLog.CreatedAtUtc;
        var activePunishments = await dbContext.Punishments
            .Where(item => item.UserId == auditLog.TargetId && item.ActionType == type && item.EndedAtUtc == null)
            .Where(item => item.ExpiresAtUtc == null || item.ExpiresAtUtc > now)
            .ToListAsync(cancellationToken);
        foreach (var punishment in activePunishments)
        {
            punishment.EndedAtUtc = now;
        }

        if (isPunished)
        {
            dbContext.Punishments.Add(new Punishment
            {
                UserId = auditLog.TargetId,
                ActionType = type,
                Reason = auditLog.Reason,
                AdministratorId = auditLog.AdministratorId,
                CreatedAtUtc = now,
                ExpiresAtUtc = expiresAtUtc
            });
        }
    }
}
