using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

public sealed class AdminAccountService : IAdminAccountService
{
    private readonly IAdminAccountRepository accountRepository;
    private readonly TimeProvider timeProvider;

    public AdminAccountService(IAdminAccountRepository accountRepository, TimeProvider timeProvider)
    {
        this.accountRepository = accountRepository;
        this.timeProvider = timeProvider;
    }

    // "locked"/"unlocked" thành true/false; để trống thì không lọc.
    private static bool? ParseFilter(string? value, string yes, string no)
    {
        var text = value?.Trim();
        if (string.Equals(text, yes, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(text, no, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return null;
    }

    public async Task<PagedResultDto<AdminAccountDto>> GetPageAsync(
        string? keyword,
        string? status,
        string? role,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);
        bool? isLocked = ParseFilter(status, "locked", "unlocked");
        bool? isAdministrator = ParseFilter(role, "administrator", "member");
        var unverifiedOnly = string.Equals(status?.Trim(), "unverified", StringComparison.OrdinalIgnoreCase);
        var mutedOnly = string.Equals(status?.Trim(), "muted", StringComparison.OrdinalIgnoreCase);
        var filter = new AdminAccountFilter(keyword, isLocked, isAdministrator, unverifiedOnly, mutedOnly);
        var result = await accountRepository.GetPageAsync(filter, timeProvider.GetUtcNow(), page, pageSize, cancellationToken);
        return new PagedResultDto<AdminAccountDto>(
            result.Items.Select(Map).ToList(),
            page,
            pageSize,
            result.TotalItems,
            (int)Math.Ceiling(result.TotalItems / (double)pageSize));
    }

    public async Task<Result<AdminAccountDto>> SetLockedAsync(
        string targetUserId,
        string administratorId,
        SetAccountLockRequest request,
        CancellationToken cancellationToken)
    {
        var isLocked = request.IsLocked;
        var reason = request.Reason?.Trim();
        if (isLocked && (string.IsNullOrWhiteSpace(reason) || reason.Length > 1000))
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Validation, null, "Lý do khóa phải có từ 1 đến 1.000 ký tự.", "reason");
        }
        if (isLocked && request.LockoutEndUtc.HasValue && request.LockoutEndUtc.Value <= timeProvider.GetUtcNow())
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Validation, null, "Thời hạn khóa phải ở tương lai.", "lockoutEndUtc");
        }
        var user = await accountRepository.GetByIdAsync(targetUserId);
        if (user is null)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.NotFound, "Không tìm thấy tài khoản", "Không tìm thấy tài khoản.");
        }
        if (isLocked && targetUserId == administratorId)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Conflict, "Không thể khóa tài khoản", "Quản trị viên không thể tự khóa tài khoản của mình.");
        }

        var isAdministrator = await accountRepository.IsAdministratorAsync(user);
        if (isLocked && isAdministrator)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Conflict, "Không thể khóa tài khoản", "Không thể khóa tài khoản quản trị viên từ chức năng này.");
        }

        var wasLocked = user.LockoutEnd.HasValue && user.LockoutEnd.Value > timeProvider.GetUtcNow();
        var result = await accountRepository.SetLockedAsync(user, isLocked, request.LockoutEndUtc, reason,
            new AdminAuditLog
            {
                AdministratorId = administratorId,
                Action = isLocked ? "account-locked" : "account-unlocked",
                TargetType = "Account",
                TargetId = user.Id,
                PreviousValue = $"locked={wasLocked};until={user.LockoutEnd:O}",
                NewValue = $"locked={isLocked};until={(isLocked ? request.LockoutEndUtc : null):O}",
                Reason = isLocked ? reason! : "Mở khóa tài khoản thành viên.",
                CreatedAtUtc = timeProvider.GetUtcNow()
            }, cancellationToken);
        if (!result.Succeeded)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.ServerError, "Không thể cập nhật tài khoản", "Không thể cập nhật trạng thái khóa tài khoản.");
        }
        return await LoadAsync(user.Id, cancellationToken);
    }

    public async Task<Result<AdminAccountDto>> SetMutedAsync(
        string targetUserId,
        string administratorId,
        SetAccountMuteRequest request,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var isMuted = request.IsMuted;
        var reason = request.Reason?.Trim();
        if (isMuted && (string.IsNullOrWhiteSpace(reason) || reason.Length > 1000))
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Validation, null, "Lý do cấm đăng bài phải có từ 1 đến 1.000 ký tự.", "reason");
        }
        if (isMuted && request.ExpiresAtUtc.HasValue && request.ExpiresAtUtc.Value <= now)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Validation, null, "Thời hạn cấm đăng bài phải ở tương lai.", "expiresAtUtc");
        }

        var current = await accountRepository.GetDataAsync(targetUserId, now, cancellationToken);
        if (current is null)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.NotFound, "Không tìm thấy tài khoản", "Không tìm thấy tài khoản.");
        }
        if (isMuted && current.IsAdministrator)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Conflict, "Không thể cấm đăng bài", "Không thể cấm quản trị viên đăng bài.");
        }
        if (!isMuted && current.ActiveMute is null)
        {
            return Result<AdminAccountDto>.Success(Map(current));
        }

        var auditLog = new AdminAuditLog
        {
            AdministratorId = administratorId,
            Action = isMuted ? "account-muted" : "account-unmuted",
            TargetType = "Account",
            TargetId = targetUserId,
            PreviousValue = $"muted={current.ActiveMute is not null};until={current.ActiveMute?.ExpiresAtUtc:O}",
            NewValue = $"muted={isMuted};until={(isMuted ? request.ExpiresAtUtc : null):O}",
            Reason = isMuted ? reason! : "Cho thành viên đăng bài lại.",
            CreatedAtUtc = now
        };
        var notification = new Notification
        {
            UserId = targetUserId,
            Type = isMuted ? "account-muted" : "account-unmuted",
            Title = isMuted ? "Bạn bị cấm đăng bài" : "Bạn đã được đăng bài trở lại",
            Message = isMuted
                ? $"Bạn chưa thể đăng bài, trả lời và tải tệp, nhưng vẫn đọc, bình chọn và theo dõi được. Thời hạn được ghi ở đầu trang. Lý do: {reason}"
                : "Quản trị viên đã gỡ lệnh cấm đăng bài cho bạn.",
            Link = "/notifications",
            SourceKey = $"account-mute:{now.ToUnixTimeMilliseconds()}",
            CreatedAtUtc = now
        };
        await accountRepository.SetMutedAsync(isMuted, request.ExpiresAtUtc, auditLog, notification, cancellationToken);
        return await LoadAsync(targetUserId, cancellationToken);
    }

    // Cấp hoặc thu quyền quản trị. Không tự đổi quyền của mình, và luôn còn ít nhất một quản trị viên.
    public async Task<Result<AdminAccountDto>> SetRoleAsync(
        string targetUserId,
        string administratorId,
        SetAccountRoleRequest request,
        CancellationToken cancellationToken)
    {
        var reason = request.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason) || reason.Length > 1000)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Validation, null, "Lý do phải có từ 1 đến 1.000 ký tự.", "reason");
        }
        if (targetUserId == administratorId)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Conflict, "Không thể đổi quyền", "Quản trị viên không thể tự đổi quyền của mình.");
        }
        var user = await accountRepository.GetByIdAsync(targetUserId);
        if (user is null)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.NotFound, "Không tìm thấy tài khoản", "Không tìm thấy tài khoản.");
        }

        var isAdministrator = await accountRepository.IsAdministratorAsync(user);
        if (isAdministrator == request.IsAdministrator)
        {
            return await LoadAsync(user.Id, cancellationToken);
        }
        if (request.IsAdministrator && (!user.EmailConfirmed || (user.LockoutEnd.HasValue && user.LockoutEnd > timeProvider.GetUtcNow())))
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Conflict, "Không thể cấp quyền",
                "Chỉ cấp quyền quản trị cho tài khoản đã xác minh email và không bị khóa.");
        }
        if (!request.IsAdministrator && await accountRepository.CountAdministratorsAsync(cancellationToken) <= 1)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.Conflict, "Không thể thu quyền", "Diễn đàn cần ít nhất một quản trị viên.");
        }

        var now = timeProvider.GetUtcNow();
        var result = await accountRepository.SetAdministratorAsync(user, request.IsAdministrator,
            new AdminAuditLog
            {
                AdministratorId = administratorId,
                Action = request.IsAdministrator ? "account-role-granted" : "account-role-revoked",
                TargetType = "Account",
                TargetId = user.Id,
                PreviousValue = isAdministrator ? "administrator" : "member",
                NewValue = request.IsAdministrator ? "administrator" : "member",
                Reason = reason,
                CreatedAtUtc = now
            },
            new Notification
            {
                UserId = user.Id,
                Type = "account-role-changed",
                Title = request.IsAdministrator ? "Bạn đã được cấp quyền quản trị" : "Quyền quản trị của bạn đã được thu lại",
                Message = request.IsAdministrator
                    ? $"Bạn có thể vào khu quản trị để kiểm duyệt nội dung. Lý do: {reason}"
                    : $"Tài khoản của bạn trở lại quyền thành viên. Lý do: {reason}",
                Link = request.IsAdministrator ? "/admin" : "/",
                SourceKey = $"account-role-changed:{user.Id}:{now.ToUnixTimeSeconds()}",
                CreatedAtUtc = now
            },
            cancellationToken);
        if (!result.Succeeded)
        {
            return Result<AdminAccountDto>.Fail(ErrorType.ServerError, "Không thể cập nhật tài khoản", "Không thể đổi quyền tài khoản.");
        }
        return await LoadAsync(user.Id, cancellationToken);
    }

    private async Task<Result<AdminAccountDto>> LoadAsync(string userId, CancellationToken cancellationToken)
    {
        var data = await accountRepository.GetDataAsync(userId, timeProvider.GetUtcNow(), cancellationToken);
        return data is null
            ? Result<AdminAccountDto>.Fail(ErrorType.NotFound, "Không tìm thấy tài khoản", "Không tìm thấy tài khoản.")
            : Result<AdminAccountDto>.Success(Map(data));
    }

    private AdminAccountDto Map(AdminAccountData data)
    {
        var user = data.User;
        return new(
            user.Id,
            user.DisplayName,
            user.Email ?? string.Empty,
            user.CreatedAtUtc,
            user.LockoutEnd.HasValue && user.LockoutEnd.Value > timeProvider.GetUtcNow(),
            data.IsAdministrator,
            user.LockoutEnd.HasValue && user.LockoutEnd.Value > timeProvider.GetUtcNow() ? user.LockReason : null,
            !user.LockoutEnd.HasValue || user.LockoutEnd <= timeProvider.GetUtcNow() || user.LockoutEnd == DateTimeOffset.MaxValue
                ? null : user.LockoutEnd,
            data.ActiveMute is null ? null : new MuteDto(data.ActiveMute.Reason, data.ActiveMute.ExpiresAtUtc),
            user.EmailConfirmed,
            data.TopicCount,
            data.AnswerCount,
            data.ViolationCount);
    }
}
