using Microsoft.EntityFrameworkCore;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed class NotificationRepository : INotificationRepository
{
    private readonly TechForumDbContext dbContext;

    public NotificationRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<NotificationPage> GetPageAsync(
        string userId,
        bool unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == userId);
        var unreadCount = await query.CountAsync(notification => notification.ReadAtUtc == null, cancellationToken);
        if (unreadOnly)
        {
            query = query.Where(notification => notification.ReadAtUtc == null);
        }
        var totalItems = unreadOnly ? unreadCount : await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(notification => notification.CreatedAtUtc)
            .ThenByDescending(notification => notification.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new NotificationPage(items, totalItems, unreadCount);
    }

    public async Task<bool> AddIfMissingAsync(Notification notification, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Notifications.AnyAsync(
            item => item.UserId == notification.UserId && item.SourceKey == notification.SourceKey,
            cancellationToken);
        if (exists)
        {
            return false;
        }
        dbContext.Notifications.Add(notification);
        return true;
    }

    public Task<Notification?> GetUnreadGroupAsync(string userId, string groupKey, CancellationToken cancellationToken)
    {
        return dbContext.Notifications
            .Include(notification => notification.Actors)
            .Where(notification => notification.UserId == userId && notification.GroupKey == groupKey && notification.ReadAtUtc == null)
            .OrderByDescending(notification => notification.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> HasActorAsync(string userId, string groupKey, string actorId, CancellationToken cancellationToken)
    {
        return dbContext.Notifications.AnyAsync(
            notification => notification.UserId == userId && notification.GroupKey == groupKey &&
                notification.Actors.Any(actor => actor.UserId == actorId),
            cancellationToken);
    }

    public Task MarkAllReadAsync(string userId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        return dbContext.Notifications
            .Where(notification => notification.UserId == userId && notification.ReadAtUtc == null)
            .ExecuteUpdateAsync(set => set.SetProperty(notification => notification.ReadAtUtc, now), cancellationToken);
    }

    public Task<Notification?> GetUnreadAsync(Guid id, string userId, CancellationToken cancellationToken)
    {
        return dbContext.Notifications.SingleOrDefaultAsync(
            notification => notification.Id == id && notification.UserId == userId && notification.ReadAtUtc == null,
            cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
