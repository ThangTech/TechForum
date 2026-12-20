using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Localization;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

public sealed class NotificationService : INotificationService
{
    private readonly INotificationRepository notificationRepository;
    private readonly TimeProvider timeProvider;
    private readonly ITextLocalizer text;

    public NotificationService(INotificationRepository notificationRepository, TimeProvider timeProvider, ITextLocalizer text)
    {
        this.notificationRepository = notificationRepository;
        this.timeProvider = timeProvider;
        this.text = text;
    }

    public async Task<NotificationPageDto> GetPageAsync(
        string userId,
        bool unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var result = await notificationRepository.GetPageAsync(userId, unreadOnly, page, pageSize, cancellationToken);
        var totalPages = result.TotalItems == 0
            ? 0
            : (int)Math.Ceiling(result.TotalItems / (double)pageSize);
        return new NotificationPageDto(
            result.Items.Select(Map).ToList(),
            page,
            pageSize,
            result.TotalItems,
            totalPages,
            result.UnreadCount);
    }

    public Task AddAcceptedAnswerAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string topicTitle,
        CancellationToken cancellationToken)
    {
        return notificationRepository.AddIfMissingAsync(new Notification
            {
                UserId = recipientId,
                Type = "accepted-answer",
                Title = "Câu trả lời được chấp nhận",
                Message = $"Câu trả lời của bạn trong “{topicTitle}” đã được chấp nhận.",
                Link = $"/topics/{topicId}#answer-{answerId}",
                SourceKey = $"accepted-answer:{topicId}:{answerId}",
                CreatedAtUtc = timeProvider.GetUtcNow()
            }, cancellationToken);
    }

    public Task AddNewAnswerAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string answerAuthorId,
        string answerAuthorName,
        string topicTitle,
        CancellationToken cancellationToken)
    {
        var groupKey = $"new-answer:{topicId}";
        return AddGroupedAsync(answerAuthorId, answerAuthorName, people => new Notification
        {
            UserId = recipientId,
            Type = "new-answer",
            Title = "Câu trả lời mới",
            Message = $"{people} đã trả lời trong “{topicTitle}”.",
            Link = $"/topics/{topicId}#answer-{answerId}",
            SourceKey = $"{groupKey}:{answerId}",
            GroupKey = groupKey,
            CreatedAtUtc = timeProvider.GetUtcNow()
        }, cancellationToken);
    }

    public async Task AddMentionAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string authorName,
        string topicTitle,
        CancellationToken cancellationToken)
    {
        var added = await notificationRepository.AddIfMissingAsync(new Notification
        {
            UserId = recipientId,
            Type = "mention",
            Title = "Bạn được nhắc tên",
            Message = $"{authorName} đã nhắc đến bạn trong “{topicTitle}”.",
            Link = $"/topics/{topicId}#answer-{answerId}",
            SourceKey = $"mention:{answerId}",
            CreatedAtUtc = timeProvider.GetUtcNow()
        }, cancellationToken);

        if (added)
        {
            await notificationRepository.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task AddUpvoteAsync(
        string recipientId,
        string voterId,
        string voterName,
        Guid topicId,
        Guid? answerId,
        string topicTitle,
        CancellationToken cancellationToken)
    {
        var groupKey = $"upvote:{answerId ?? topicId}";
        // Rút phiếu rồi bình chọn lại thì không báo thêm.
        if (await notificationRepository.HasActorAsync(recipientId, groupKey, voterId, cancellationToken))
        {
            return;
        }

        await AddGroupedAsync(voterId, voterName, people => new Notification
        {
            UserId = recipientId,
            Type = "upvote",
            Title = "Bình chọn tốt mới",
            Message = answerId is null
                ? $"{people} đã bình chọn tốt cho “{topicTitle}”."
                : $"{people} đã bình chọn tốt cho câu trả lời của bạn trong “{topicTitle}”.",
            Link = answerId is null ? $"/topics/{topicId}" : $"/topics/{topicId}#answer-{answerId}",
            SourceKey = $"{groupKey}:{voterId}",
            GroupKey = groupKey,
            CreatedAtUtc = timeProvider.GetUtcNow()
        }, cancellationToken);
    }

    public async Task AddNewFollowerAsync(
        string recipientId,
        string followerId,
        string followerName,
        CancellationToken cancellationToken)
    {
        const string groupKey = "new-follower";
        if (await notificationRepository.HasActorAsync(recipientId, groupKey, followerId, cancellationToken))
        {
            return;
        }

        await AddGroupedAsync(followerId, followerName, people => new Notification
        {
            UserId = recipientId,
            Type = "new-follower",
            Title = "Người theo dõi mới",
            Message = $"{people} đã theo dõi bạn.",
            Link = $"/members/{followerId}",
            SourceKey = $"new-follower:{followerId}",
            GroupKey = groupKey,
            CreatedAtUtc = timeProvider.GetUtcNow()
        }, cancellationToken);
    }

    // Nhóm đang có thông báo chưa đọc thì cập nhật thông báo đó và đưa lên đầu; chưa có thì tạo mới.
    private async Task AddGroupedAsync(
        string actorId,
        string actorName,
        Func<string, Notification> createNotification,
        CancellationToken cancellationToken)
    {
        var notification = createNotification(actorName);
        var group = await notificationRepository.GetUnreadGroupAsync(notification.UserId, notification.GroupKey!, cancellationToken);
        if (group is null)
        {
            notification.Actors.Add(new NotificationActor { UserId = actorId });
            if (await notificationRepository.AddIfMissingAsync(notification, cancellationToken))
            {
                await notificationRepository.SaveChangesAsync(cancellationToken);
            }
            return;
        }

        if (group.Actors.All(actor => actor.UserId != actorId))
        {
            group.Actors.Add(new NotificationActor { UserId = actorId });
        }
        var otherCount = group.Actors.Count - 1;
        var people = otherCount == 0 ? actorName : $"{actorName} và {otherCount} người khác";
        group.Message = createNotification(people).Message;
        group.Link = notification.Link;
        group.CreatedAtUtc = notification.CreatedAtUtc;
        await notificationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task AddMediaReviewedAsync(
        string recipientId,
        Guid topicId,
        string topicTitle,
        MediaReviewOutcome outcome,
        bool isVideo,
        string? reason,
        CancellationToken cancellationToken)
    {
        var kind = isVideo ? "Video" : "Ảnh";
        var now = timeProvider.GetUtcNow();
        var approved = outcome is MediaReviewOutcome.VideoShown or MediaReviewOutcome.TopicPublished;
        var (title, message) = outcome switch
        {
            MediaReviewOutcome.TopicPublished => ("Bài đã được đăng", $"{kind} đã được duyệt, bài \"{topicTitle}\" đã hiện cho mọi người."),
            MediaReviewOutcome.VideoShown => ($"{kind} đã được duyệt", $"{kind} mới trong bài \"{topicTitle}\" đã hiện cho mọi người."),
            MediaReviewOutcome.TopicBackToDraft => ($"{kind} bị gỡ, bài về bản nháp",
                $"{kind} trong bài \"{topicTitle}\" đã bị gỡ. Lý do: {reason?.TrimEnd('.')}. Bài đã chuyển về bản nháp, bạn có thể sửa rồi đăng lại."),
            _ => ($"{kind} bị gỡ khỏi bài", $"{kind} trong bài \"{topicTitle}\" đã bị gỡ. Lý do: {reason}")
        };
        var added = await notificationRepository.AddIfMissingAsync(new Notification
        {
            UserId = recipientId,
            Type = approved ? "media-approved" : "media-rejected",
            Title = title,
            Message = message,
            // Bài về bản nháp thì mở trang sửa; còn lại mở bài.
            Link = outcome == MediaReviewOutcome.TopicBackToDraft ? $"/topics/{topicId}/edit" : $"/topics/{topicId}",
            // Mỗi lần duyệt là một thông báo riêng, kể cả với cùng một bài.
            SourceKey = $"media-review:{topicId}:{now.ToUnixTimeMilliseconds()}",
            CreatedAtUtc = now
        }, cancellationToken);

        if (added)
        {
            await notificationRepository.SaveChangesAsync(cancellationToken);
        }
    }

    public Task MarkAllReadAsync(string userId, CancellationToken cancellationToken)
    {
        return notificationRepository.MarkAllReadAsync(userId, timeProvider.GetUtcNow(), cancellationToken);
    }

    public async Task<bool> MarkReadAsync(
        Guid id,
        string userId,
        CancellationToken cancellationToken)
    {
        var notification = await notificationRepository.GetUnreadAsync(id, userId, cancellationToken);
        if (notification is null)
        {
            return false;
        }
        notification.ReadAtUtc = timeProvider.GetUtcNow();
        await notificationRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Thông báo lưu câu tiếng Việt; đọc ra thì dịch theo ngôn ngữ người xem đang chọn.
    private NotificationDto Map(Notification notification)
    {
        return new(
            notification.Id,
            notification.Type,
            text.Text(notification.Title),
            text.Text(notification.Message),
            notification.Link,
            notification.CreatedAtUtc,
            notification.ReadAtUtc);
    }
}
