using Microsoft.EntityFrameworkCore;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

// Chỉ đếm hoạt động; cách cộng điểm và xếp hạng nằm ở RankingService.
public sealed class RankingRepository : IRankingRepository
{
    private readonly TechForumDbContext dbContext;

    public RankingRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<TopicActivityData>> GetTopicActivityAsync(
        DateTimeOffset? sinceUtc,
        DateTimeOffset scoreVisibleBeforeUtc,
        Guid? categoryId,
        CancellationToken cancellationToken)
    {
        var topics = dbContext.Topics.AsNoTracking().Where(TopicVisibility.IsPublic);
        if (categoryId.HasValue)
        {
            topics = topics.Where(topic => topic.CategoryId == categoryId.Value);
        }

        var views = await CountViewsAsync(topics, sinceUtc, cancellationToken);

        var topicVotes = dbContext.UserVotes.AsNoTracking()
            .Where(vote => vote.TargetType == VoteTargetType.Topic && vote.Value > 0)
            .Where(vote => topics.Any(topic => topic.Id == vote.TargetId && topic.PublishedAtUtc <= scoreVisibleBeforeUtc));
        var bookmarks = dbContext.TopicBookmarks.AsNoTracking()
            .Where(bookmark => topics.Any(topic => topic.Id == bookmark.TopicId && topic.AuthorId != bookmark.UserId));
        var answers = dbContext.Answers.AsNoTracking()
            .Where(AnswerVisibility.IsPublic)
            .Where(answer => topics.Any(topic => topic.Id == answer.TopicId && topic.AuthorId != answer.AuthorId));
        if (sinceUtc is not null)
        {
            var since = sinceUtc.Value;
            topicVotes = topicVotes.Where(vote => vote.CreatedAtUtc >= since);
            bookmarks = bookmarks.Where(bookmark => bookmark.CreatedAtUtc >= since);
            answers = answers.Where(answer => answer.CreatedAtUtc >= since);
        }

        var upvoteCounts = await CountByTopicAsync(topicVotes.Select(vote => vote.TargetId), cancellationToken);
        var bookmarkCounts = await CountByTopicAsync(bookmarks.Select(bookmark => bookmark.TopicId), cancellationToken);
        var answerCounts = await CountByTopicAsync(answers.Select(answer => answer.TopicId), cancellationToken);

        // Chỉ những bài có ít nhất một hoạt động trong khoảng thời gian.
        var activeIds = views.Keys
            .Union(upvoteCounts.Keys)
            .Union(bookmarkCounts.Keys)
            .Union(answerCounts.Keys)
            .ToList();
        if (activeIds.Count == 0)
        {
            return [];
        }

        var details = await topics
            .Where(topic => activeIds.Contains(topic.Id))
            .Select(topic => new { topic.Id, topic.AuthorId, PublishedAtUtc = topic.PublishedAtUtc!.Value })
            .ToListAsync(cancellationToken);
        return details
            .Select(topic => new TopicActivityData(
                topic.Id,
                topic.AuthorId,
                topic.PublishedAtUtc,
                views.GetValueOrDefault(topic.Id),
                upvoteCounts.GetValueOrDefault(topic.Id),
                bookmarkCounts.GetValueOrDefault(topic.Id),
                answerCounts.GetValueOrDefault(topic.Id)))
            .ToList();
    }

    public async Task<IReadOnlyDictionary<string, int>> GetAnswerUpvotesByAuthorAsync(
        DateTimeOffset? sinceUtc,
        DateTimeOffset scoreVisibleBeforeUtc,
        CancellationToken cancellationToken)
    {
        var answers = dbContext.Answers.AsNoTracking()
            .Where(AnswerVisibility.IsPublic)
            .WhereTopicIsPublic(answer => answer.Topic)
            .Where(answer => answer.CreatedAtUtc <= scoreVisibleBeforeUtc);
        var votes = dbContext.UserVotes.AsNoTracking()
            .Where(vote => vote.TargetType == VoteTargetType.Answer && vote.Value > 0);
        if (sinceUtc is not null)
        {
            var since = sinceUtc.Value;
            votes = votes.Where(vote => vote.CreatedAtUtc >= since);
        }

        return await votes
            .Join(answers, vote => vote.TargetId, answer => answer.Id, (vote, answer) => answer.AuthorId)
            .GroupBy(authorId => authorId)
            .Select(group => new { AuthorId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.AuthorId, item => item.Count, cancellationToken);
    }

    public async Task<IReadOnlySet<string>> GetLockedUserIdsAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken)
    {
        var ids = await dbContext.Users.AsNoTracking()
            .Where(user => user.LockoutEnd != null && user.LockoutEnd > nowUtc)
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);
        return ids.ToHashSet();
    }

    public async Task<IReadOnlyList<RankedTopicData>> GetTopicsAsync(
        IReadOnlyCollection<Guid> topicIds,
        CancellationToken cancellationToken)
    {
        if (topicIds.Count == 0)
        {
            return [];
        }

        return await dbContext.Topics.AsNoTracking()
            .Where(TopicVisibility.IsPublic)
            .Where(topic => topicIds.Contains(topic.Id))
            .Select(topic => new RankedTopicData(
                topic.Id,
                topic.Title,
                topic.Type,
                topic.CategoryId,
                topic.Category.Name,
                topic.Category.Slug,
                topic.AuthorId,
                topic.Author.DisplayName))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RankedAuthorData>> GetAuthorsAsync(
        IReadOnlyCollection<string> userIds,
        CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return [];
        }

        return await dbContext.Users.AsNoTracking()
            .Where(user => userIds.Contains(user.Id))
            .Select(user => new RankedAuthorData(
                user.Id,
                user.DisplayName,
                user.AvatarUrl,
                user.Bio,
                user.Reputation,
                dbContext.UserFollows.Count(follow => follow.FollowingId == user.Id)))
            .ToListAsync(cancellationToken);
    }

    // Mọi lúc: dùng tổng lượt đọc lưu sẵn trên bài. Trong một khoảng: đếm bảng TopicViews (mỗi người một lượt mỗi ngày).
    private async Task<Dictionary<Guid, int>> CountViewsAsync(
        IQueryable<Topic> topics,
        DateTimeOffset? sinceUtc,
        CancellationToken cancellationToken)
    {
        if (sinceUtc is null)
        {
            return await topics
                .Where(topic => topic.ViewCount > 0)
                .Select(topic => new { topic.Id, topic.ViewCount })
                .ToDictionaryAsync(item => item.Id, item => item.ViewCount, cancellationToken);
        }

        var since = sinceUtc.Value;
        var viewedTopicIds = dbContext.TopicViews.AsNoTracking()
            .Where(view => view.FirstViewedAtUtc >= since)
            .Where(view => topics.Any(topic => topic.Id == view.TopicId))
            .Select(view => view.TopicId);
        return await CountByTopicAsync(viewedTopicIds, cancellationToken);
    }

    private static Task<Dictionary<Guid, int>> CountByTopicAsync(IQueryable<Guid> topicIds, CancellationToken cancellationToken)
    {
        return topicIds
            .GroupBy(topicId => topicId)
            .Select(group => new { TopicId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.TopicId, item => item.Count, cancellationToken);
    }
}
