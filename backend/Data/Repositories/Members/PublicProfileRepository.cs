using Microsoft.EntityFrameworkCore;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;

namespace TechForum.Api.Data.Repositories;

public sealed class PublicProfileRepository : IPublicProfileRepository
{
    private readonly TechForumDbContext dbContext;
    private readonly TimeProvider timeProvider;

    public PublicProfileRepository(TechForumDbContext dbContext, TimeProvider timeProvider)
    {
        this.dbContext = dbContext;
        this.timeProvider = timeProvider;
    }

    public async Task<PublicProfileData?> GetByUserIdAsync(
        string userId,
        string? viewerId,
        CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == userId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        var topics = dbContext.Topics
            .AsNoTracking()
            .Where(topic => topic.AuthorId == userId)
            .Where(TopicVisibility.IsPublic);

        // Một truy vấn cho số bài theo loại và tổng lượt đọc.
        var byType = await topics
            .GroupBy(topic => topic.Type)
            .Select(group => new { Type = group.Key, Count = group.Count(), Views = group.Sum(topic => (long)topic.ViewCount) })
            .ToListAsync(cancellationToken);
        var publishedTopicCount = byType.Sum(item => item.Count);
        var answers = dbContext.Answers.AsNoTracking()
            .Where(AnswerVisibility.IsPublic)
            .WhereTopicIsPublic(answer => answer.Topic)
            .Where(answer => answer.AuthorId == userId);
        var publicAnswerCount = await answers.CountAsync(cancellationToken);
        // Bình chọn tốt nhận được trên bài và câu trả lời còn công khai.
        var receivedUpvoteCount = await dbContext.UserVotes.AsNoTracking()
            .Where(vote => vote.Value > 0)
            .CountAsync(vote =>
                (vote.TargetType == VoteTargetType.Topic && topics.Any(topic => topic.Id == vote.TargetId)) ||
                (vote.TargetType == VoteTargetType.Answer && answers.Any(answer => answer.Id == vote.TargetId)),
                cancellationToken);
        var followerCount = await dbContext.UserFollows.AsNoTracking()
            .CountAsync(follow => follow.FollowingId == userId, cancellationToken);
        var followingCount = await dbContext.UserFollows.AsNoTracking()
            .CountAsync(follow => follow.FollowerId == userId, cancellationToken);
        var isFollowedByViewer = viewerId is not null && await dbContext.UserFollows.AsNoTracking()
            .AnyAsync(follow => follow.FollowerId == viewerId && follow.FollowingId == userId, cancellationToken);
        var skills = await GetSkillsAsync(userId, topics, cancellationToken);
        var recentTopics = await topics
            .OrderByDescending(topic => topic.PublishedAtUtc)
            .ThenByDescending(topic => topic.Id)
            .Take(5)
            .Include(topic => topic.Category)
            .Include(topic => topic.Author)
            .Include(topic => topic.TopicTags)
                .ThenInclude(item => item.Tag)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return new PublicProfileData(
            user,
            publishedTopicCount,
            publicAnswerCount,
            receivedUpvoteCount,
            followerCount,
            followingCount,
            isFollowedByViewer,
            skills,
            recentTopics,
            byType.Where(item => item.Type == TopicType.Article).Sum(item => item.Count),
            byType.Where(item => item.Type == TopicType.Question).Sum(item => item.Count),
            byType.Sum(item => item.Views));
    }

    public async Task<(IReadOnlyList<MemberAnswerData> Items, int TotalItems)?> GetPublicAnswersPageAsync(
        string userId,
        int page,
        int pageSize,
        bool byScore,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.Users.AsNoTracking().AnyAsync(user => user.Id == userId, cancellationToken))
        {
            return null;
        }

        var answers = dbContext.Answers.AsNoTracking()
            .Where(AnswerVisibility.IsPublic)
            .WhereTopicIsPublic(answer => answer.Topic)
            .Where(answer => answer.AuthorId == userId);
        var totalItems = await answers.CountAsync(cancellationToken);

        // Điểm của câu trả lời còn mới bị ẩn, nên khi xếp theo điểm nó tính là 0 (thứ tự không làm lộ điểm).
        var hiddenSince = timeProvider.GetUtcNow().AddHours(-ReputationRules.ScoreHiddenHours);
        var ordered = byScore
            ? answers.OrderByDescending(answer => answer.CreatedAtUtc <= hiddenSince ? answer.Score : 0)
                .ThenByDescending(answer => answer.CreatedAtUtc)
            : answers.OrderByDescending(answer => answer.CreatedAtUtc);
        var items = await ordered
            .ThenByDescending(answer => answer.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(answer => new MemberAnswerData(
                answer.Id,
                answer.TopicId,
                answer.Topic.Title,
                answer.BodyHtml,
                answer.CreatedAtUtc,
                answer.Score,
                answer.Topic.Type == TopicType.Question && answer.Topic.AcceptedAnswerId == answer.Id,
                answer.ParentAnswerId != null))
            .ToListAsync(cancellationToken);
        return (items, totalItems);
    }

    private const int MaxSkills = 12;

    // Kỹ năng tự chọn đứng trước; chỗ còn lại lấy các thẻ xuất hiện nhiều nhất trong nội dung công khai,
    // nên người chưa chọn gì vẫn có kỹ năng như trước.
    private async Task<IReadOnlyList<ProfileSkillData>> GetSkillsAsync(
        string userId,
        IQueryable<Topic> topics,
        CancellationToken cancellationToken)
    {
        var chosen = await dbContext.UserSkills.AsNoTracking()
            .Where(skill => skill.UserId == userId && skill.Tag.IsActive)
            .OrderBy(skill => skill.Tag.Name)
            .ThenBy(skill => skill.TagId)
            .Select(skill => new { skill.TagId, skill.Tag.Name, skill.Tag.Slug })
            .ToListAsync(cancellationToken);
        var chosenIds = chosen.Select(skill => skill.TagId).ToList();

        var counts = await topics
            .SelectMany(topic => topic.TopicTags)
            .Where(topicTag => topicTag.Tag.IsActive)
            .GroupBy(topicTag => new { topicTag.TagId, topicTag.Tag.Name, topicTag.Tag.Slug })
            .Select(group => new ProfileSkillData(group.Key.TagId, group.Key.Name, group.Key.Slug, group.Count(), false))
            .ToListAsync(cancellationToken);
        var countByTag = counts.ToDictionary(item => item.TagId, item => item.TopicCount);

        var result = chosen
            .Select(skill => new ProfileSkillData(
                skill.TagId, skill.Name, skill.Slug, countByTag.GetValueOrDefault(skill.TagId), true))
            .ToList();
        result.AddRange(counts
            .Where(item => !chosenIds.Contains(item.TagId))
            .OrderByDescending(item => item.TopicCount)
            .ThenBy(item => item.Name)
            .Take(Math.Max(0, MaxSkills - result.Count)));
        return result;
    }
}
