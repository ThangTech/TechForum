using Microsoft.EntityFrameworkCore;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed class PunishmentRepository : IPunishmentRepository
{
    private readonly TechForumDbContext dbContext;

    public PunishmentRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task<Punishment?> GetActiveMuteAsync(string userId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        return dbContext.Punishments
            .AsNoTracking()
            .Where(item => item.UserId == userId && item.ActionType == PunishmentType.Mute)
            .Where(item => item.EndedAtUtc == null && (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now))
            .OrderByDescending(item => item.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Punishment>> GetHistoryAsync(string userId, CancellationToken cancellationToken)
    {
        return await dbContext.Punishments
            .AsNoTracking()
            .Include(item => item.Administrator)
            .Where(item => item.UserId == userId)
            .OrderByDescending(item => item.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
