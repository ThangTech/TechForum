using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;

namespace TechForum.Api.Services;

public sealed class RelatedTopicService : IRelatedTopicService
{
    // Số bài gợi ý ở cột phải của trang đọc bài.
    private const int Limit = 5;

    private readonly IRelatedTopicRepository repository;
    private readonly TimeProvider timeProvider;

    public RelatedTopicService(IRelatedTopicRepository repository, TimeProvider timeProvider)
    {
        this.repository = repository;
        this.timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<RelatedTopicDto>?> GetPublicRelatedAsync(
        Guid topicId,
        CancellationToken cancellationToken)
    {
        var topics = await repository.GetPublicRelatedAsync(topicId, Limit, cancellationToken);
        if (topics is null)
        {
            return null;
        }

        var now = timeProvider.GetUtcNow();
        return topics.Select(topic => ToDto(topic, ReputationRules.IsScoreHidden(topic.PublishedAtUtc, now))).ToList();
    }

    private static RelatedTopicDto ToDto(RelatedTopicData topic, bool scoreHidden)
    {
        return new RelatedTopicDto(
            topic.Id,
            topic.Title,
            topic.Summary,
            topic.Type == TopicType.Question ? "question" : "article",
            new TopicCategoryDto(topic.CategoryId, topic.CategoryName, topic.CategorySlug),
            new TopicAuthorDto(topic.AuthorId, topic.AuthorDisplayName),
            topic.PublishedAtUtc,
            topic.SharedTagCount,
            topic.IsSameCategory,
            topic.ViewCount,
            ReputationRules.ShownScore(topic.Score, scoreHidden),
            scoreHidden);
    }
}
