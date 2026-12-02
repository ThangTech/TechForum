using TechForum.Api.Dtos;

namespace TechForum.Api.Data.Repositories;

public interface ITopicEngagementRepository
{
    // Ghi gộp các lượt xem đang chờ; bỏ qua bài không còn công khai và lượt đã có trong ngày. Trả số lượt mới ghi.
    Task<int> RecordViewsAsync(IReadOnlyList<TechForum.Api.Services.PendingTopicView> views, CancellationToken cancellationToken);
    Task<TopicEngagementDto?> RecordShareAsync(Guid topicId, CancellationToken cancellationToken);
}
