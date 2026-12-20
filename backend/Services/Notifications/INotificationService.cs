using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface INotificationService
{
    Task<NotificationPageDto> GetPageAsync(
        string userId,
        bool unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAcceptedAnswerAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string topicTitle,
        CancellationToken cancellationToken);

    // Nhiều người trả lời cùng một bài được gộp: "A và 3 người khác đã trả lời...".
    Task AddNewAnswerAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string answerAuthorId,
        string answerAuthorName,
        string topicTitle,
        CancellationToken cancellationToken);

    // Mỗi người chỉ được báo một lần cho mỗi câu trả lời.
    Task AddMentionAsync(
        string recipientId,
        Guid topicId,
        Guid answerId,
        string authorName,
        string topicTitle,
        CancellationToken cancellationToken);

    // Chỉ báo bình chọn tốt, mỗi người một lần cho mỗi nội dung. answerId để trống khi bình chọn cho bài.
    Task AddUpvoteAsync(
        string recipientId,
        string voterId,
        string voterName,
        Guid topicId,
        Guid? answerId,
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

    Task MarkAllReadAsync(string userId, CancellationToken cancellationToken);

    Task<bool> MarkReadAsync(
        Guid id,
        string userId,
        CancellationToken cancellationToken);
}
