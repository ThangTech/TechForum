using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface ITopicEngagementService
{
    // Chỉ giữ lượt xem trong bộ nhớ (TopicViewBuffer), không chạm database.
    void RecordView(Guid topicId, string visitorKey);
    Task<TopicEngagementDto?> RecordShareAsync(Guid topicId, CancellationToken cancellationToken);
}
