using Microsoft.EntityFrameworkCore;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed class AuthorSuggestionRepository : IAuthorSuggestionRepository
{
    private readonly TechForumDbContext dbContext;

    public AuthorSuggestionRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<ViewerInterestData> GetInterestsAsync(
        string viewerId,
        string viewerKeyHash,
        DateTimeOffset readSinceUtc,
        CancellationToken cancellationToken)
    {
        var publicTopics = dbContext.Topics.AsNoTracking().Where(TopicVisibility.IsPublic);

        var skillTagIds = await dbContext.UserSkills.AsNoTracking()
            .Where(skill => skill.UserId == viewerId && skill.Tag.IsActive)
            .Select(skill => skill.TagId)
            .ToListAsync(cancellationToken);

        // Bảng TopicViews có một dòng mỗi ngày, nên lấy riêng từng bài trước khi đếm.
        var readTopicIds = dbContext.TopicViews.AsNoTracking()
            .Where(view => view.VisitorKeyHash == viewerKeyHash && view.FirstViewedAtUtc >= readSinceUtc)
            .Select(view => view.TopicId)
            .Distinct();
        var readTopics = publicTopics.Where(topic => readTopicIds.Contains(topic.Id));

        var likedTopicIds = dbContext.TopicBookmarks.AsNoTracking()
            .Where(bookmark => bookmark.UserId == viewerId)
            .Select(bookmark => bookmark.TopicId)
            .Union(dbContext.UserVotes.AsNoTracking()
                .Where(vote => vote.UserId == viewerId && vote.TargetType == VoteTargetType.Topic && vote.Value > 0)
                .Select(vote => vote.TargetId));
        var likedTopics = publicTopics.Where(topic => likedTopicIds.Contains(topic.Id));

        var readTagCounts = await CountTagsAsync(readTopics, cancellationToken);
        var likedTagCounts = await CountTagsAsync(likedTopics, cancellationToken);
        var readCountsByAuthor = await readTopics
            .Where(topic => topic.AuthorId != viewerId)
            .GroupBy(topic => topic.AuthorId)
            .Select(group => new { AuthorId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.AuthorId, item => item.Count, cancellationToken);

        return new ViewerInterestData(skillTagIds, readTagCounts, likedTagCounts, readCountsByAuthor);
    }

    public async Task<IReadOnlyList<AuthorTagData>> GetAuthorTagCountsAsync(
        IReadOnlyCollection<Guid> tagIds,
        CancellationToken cancellationToken)
    {
        if (tagIds.Count == 0)
        {
            return [];
        }

        return await dbContext.TopicTags.AsNoTracking()
            .Where(topicTag => tagIds.Contains(topicTag.TagId))
            .WhereTopicIsPublic(topicTag => topicTag.Topic)
            .GroupBy(topicTag => new { topicTag.Topic.AuthorId, topicTag.TagId, topicTag.Tag.Name })
            .Select(group => new AuthorTagData(group.Key.AuthorId, group.Key.TagId, group.Key.Name, group.Count()))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlySet<string>> GetUnavailableIdsAsync(
        string? viewerId,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken)
    {
        var ids = dbContext.Users.AsNoTracking()
            .Where(user => user.LockoutEnd != null && user.LockoutEnd > nowUtc)
            .Select(user => user.Id);
        if (viewerId is not null)
        {
            ids = ids.Union(dbContext.UserFollows.AsNoTracking()
                .Where(follow => follow.FollowerId == viewerId)
                .Select(follow => follow.FollowingId));
        }

        return (await ids.ToListAsync(cancellationToken)).ToHashSet();
    }

    public async Task<IReadOnlyList<SuggestedAuthorData>> GetAuthorsAsync(
        IReadOnlyCollection<string> userIds,
        CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return [];
        }

        return await dbContext.Users.AsNoTracking()
            .Where(user => userIds.Contains(user.Id))
            .Select(user => new SuggestedAuthorData(
                user.Id,
                user.DisplayName,
                user.AvatarUrl,
                user.Bio,
                user.Reputation,
                dbContext.UserFollows.Count(follow => follow.FollowingId == user.Id)))
            .ToListAsync(cancellationToken);
    }

    // Số bài có mỗi thẻ (chỉ thẻ còn dùng).
    private static Task<Dictionary<Guid, int>> CountTagsAsync(IQueryable<Topic> topics, CancellationToken cancellationToken)
    {
        return topics
            .SelectMany(topic => topic.TopicTags)
            .Where(topicTag => topicTag.Tag.IsActive)
            .GroupBy(topicTag => topicTag.TagId)
            .Select(group => new { TagId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.TagId, item => item.Count, cancellationToken);
    }
}
