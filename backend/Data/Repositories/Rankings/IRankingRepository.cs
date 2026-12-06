namespace TechForum.Api.Data.Repositories;

public interface IRankingRepository
{
    // sinceUtc null là mọi lúc. Phiếu trên bài/câu trả lời đăng sau scoreVisibleBeforeUtc (điểm còn ẩn) không được đếm.
    Task<IReadOnlyList<TopicActivityData>> GetTopicActivityAsync(
        DateTimeOffset? sinceUtc,
        DateTimeOffset scoreVisibleBeforeUtc,
        Guid? categoryId,
        CancellationToken cancellationToken);

    // Số bình chọn tốt nhận được trên câu trả lời công khai, theo tác giả câu trả lời.
    Task<IReadOnlyDictionary<string, int>> GetAnswerUpvotesByAuthorAsync(
        DateTimeOffset? sinceUtc,
        DateTimeOffset scoreVisibleBeforeUtc,
        CancellationToken cancellationToken);

    // Tài khoản đang bị khóa hoặc đã xóa (cũng là khóa vĩnh viễn); không đưa lên bảng tác giả.
    Task<IReadOnlySet<string>> GetLockedUserIdsAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken);

    Task<IReadOnlyList<RankedTopicData>> GetTopicsAsync(IReadOnlyCollection<Guid> topicIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<RankedAuthorData>> GetAuthorsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken);
}
