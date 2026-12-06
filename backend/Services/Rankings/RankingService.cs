using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

// Bảng xếp hạng bài viết và tác giả theo hoạt động trong một khoảng thời gian (xem RankingRules).
public sealed class RankingService : IRankingService
{
    private readonly IRankingRepository repository;
    private readonly TimeProvider timeProvider;

    public RankingService(IRankingRepository repository, TimeProvider timeProvider)
    {
        this.repository = repository;
        this.timeProvider = timeProvider;
    }

    public async Task<RankingDto<RankedTopicDto>> GetTopicsAsync(TopicRankingQuery query, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var period = NormalizePeriod(query.Period);
        var activity = await repository.GetTopicActivityAsync(
            TopicRepository.GetTopSince(period, now),
            ScoreVisibleBefore(now),
            query.CategoryId,
            cancellationToken);

        // Bằng độ hot thì bài mới hơn đứng trước.
        var ranked = activity
            .Select(item => new { Activity = item, Heat = RankingRules.TopicHeat(item) })
            .Where(item => item.Heat > 0)
            .OrderByDescending(item => item.Heat)
            .ThenByDescending(item => item.Activity.PublishedAtUtc)
            .ThenBy(item => item.Activity.TopicId)
            .Take(query.Limit)
            .ToList();
        var topics = (await repository.GetTopicsAsync(ranked.Select(item => item.Activity.TopicId).ToList(), cancellationToken))
            .ToDictionary(topic => topic.Id);

        var items = new List<RankedTopicDto>();
        foreach (var item in ranked)
        {
            // Bài vừa bị ẩn hoặc xóa giữa hai truy vấn thì bỏ qua.
            if (!topics.TryGetValue(item.Activity.TopicId, out var topic))
            {
                continue;
            }

            items.Add(new RankedTopicDto(
                items.Count + 1,
                topic.Id,
                topic.Title,
                topic.Type.ToString(),
                new TopicCategoryDto(topic.CategoryId, topic.CategoryName, topic.CategorySlug),
                new TopicAuthorDto(topic.AuthorId, topic.AuthorName),
                item.Heat,
                item.Activity.Views,
                item.Activity.Answers));
        }

        return new RankingDto<RankedTopicDto>(period, now, items);
    }

    public async Task<RankingDto<RankedAuthorDto>> GetAuthorsAsync(RankingQuery query, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var period = NormalizePeriod(query.Period);
        var since = TopicRepository.GetTopSince(period, now);
        var activity = await repository.GetTopicActivityAsync(since, ScoreVisibleBefore(now), null, cancellationToken);
        var answerUpvotes = await repository.GetAnswerUpvotesByAuthorAsync(since, ScoreVisibleBefore(now), cancellationToken);
        var lockedIds = await repository.GetLockedUserIdsAsync(now, cancellationToken);

        var topicHeatByAuthor = activity
            .GroupBy(item => item.AuthorId)
            .ToDictionary(group => group.Key, group => group.Sum(RankingRules.TopicHeat));
        var authorIds = topicHeatByAuthor.Keys.Union(answerUpvotes.Keys);

        // Bằng điểm thì xếp theo mã để thứ tự không đổi giữa các lần tải.
        var ranked = authorIds
            .Where(authorId => !lockedIds.Contains(authorId))
            .Select(authorId => new
            {
                AuthorId = authorId,
                Heat = RankingRules.AuthorHeat(
                    topicHeatByAuthor.GetValueOrDefault(authorId),
                    answerUpvotes.GetValueOrDefault(authorId)),
            })
            .Where(item => item.Heat > 0)
            .OrderByDescending(item => item.Heat)
            .ThenBy(item => item.AuthorId, StringComparer.Ordinal)
            .Take(query.Limit)
            .ToList();
        var authors = (await repository.GetAuthorsAsync(ranked.Select(item => item.AuthorId).ToList(), cancellationToken))
            .ToDictionary(author => author.Id);

        var items = new List<RankedAuthorDto>();
        foreach (var item in ranked)
        {
            if (!authors.TryGetValue(item.AuthorId, out var author))
            {
                continue;
            }

            items.Add(new RankedAuthorDto(
                items.Count + 1,
                author.Id,
                author.DisplayName,
                author.AvatarUrl,
                author.Bio,
                item.Heat,
                ReputationRules.ForDisplay(author.Reputation),
                author.FollowerCount));
        }

        return new RankingDto<RankedAuthorDto>(period, now, items);
    }

    private static string NormalizePeriod(string? period)
    {
        return string.IsNullOrWhiteSpace(period) ? RankingRules.DefaultPeriod : period.ToLowerInvariant();
    }

    // Phiếu trên nội dung còn trong thời gian ẩn điểm không được tính, để bảng xếp hạng không làm lộ điểm.
    private static DateTimeOffset ScoreVisibleBefore(DateTimeOffset now)
    {
        return now.AddHours(-ReputationRules.ScoreHiddenHours);
    }
}
