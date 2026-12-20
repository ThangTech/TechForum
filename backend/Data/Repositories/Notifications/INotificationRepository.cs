using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public interface INotificationRepository
{
    Task<NotificationPage> GetPageAsync(
        string userId,
        bool unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<bool> AddIfMissingAsync(Notification notification, CancellationToken cancellationToken);

    // Thông báo gộp chưa đọc của nhóm, kèm những người đã có trong đó.
    Task<Notification?> GetUnreadGroupAsync(string userId, string groupKey, CancellationToken cancellationToken);

    // Người này đã từng có trong một thông báo của nhóm, kể cả thông báo đã đọc.
    Task<bool> HasActorAsync(string userId, string groupKey, string actorId, CancellationToken cancellationToken);

    Task MarkAllReadAsync(string userId, DateTimeOffset now, CancellationToken cancellationToken);

    Task<Notification?> GetUnreadAsync(Guid id, string userId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
