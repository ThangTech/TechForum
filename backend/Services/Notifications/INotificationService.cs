using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface INotificationService
{
    Task<NotificationPageDto> GetPageAsync(
        string userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAcceptedAnswerAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string topicTitle,
        CancellationToken cancellationToken);

    Task AddNewAnswerAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string answerAuthorName,
        string topicTitle,
        CancellationToken cancellationToken);

    // Mỗi người theo dõi chỉ báo một lần, kể cả khi bỏ theo dõi rồi theo dõi lại.
    Task AddNewFollowerAsync(string recipientId, string followerId, string followerName, CancellationToken cancellationToken);

    // Video trong bài đã được duyệt hoặc bị gỡ (kèm lý do).
    Task AddMediaReviewedAsync(
        string recipientId,
        Guid topicId,
        string topicTitle,
        MediaReviewOutcome outcome,
        bool isVideo,
        string? reason,
        CancellationToken cancellationToken);

    Task<bool> MarkReadAsync(
        Guid id,
        string userId,
        CancellationToken cancellationToken);
}
