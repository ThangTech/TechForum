using Microsoft.EntityFrameworkCore;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;

namespace TechForum.Api.Data.Repositories;

// Chỉ đếm; chọn khoảng ngày, so sánh kỳ trước và ẩn điểm bài mới nằm ở CreatorStatsService.
public sealed class CreatorStatsRepository : ICreatorStatsRepository
{
    private readonly TechForumDbContext dbContext;

    public CreatorStatsRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<CreatorTotalsData> GetTotalsAsync(string authorId, CancellationToken cancellationToken)
    {
        var topics = AuthorTopics(authorId);
        var topicCount = await topics.CountAsync(cancellationToken);
        var viewCount = await topics.SumAsync(topic => topic.ViewCount, cancellationToken);
        var upvoteCount = await ReceivedUpvotes(authorId).CountAsync(cancellationToken);
        var bookmarkCount = await ReceivedBookmarks(authorId).CountAsync(cancellationToken);
        var answerCount = await ReceivedAnswers(authorId).CountAsync(cancellationToken);
        var followerCount = await dbContext.UserFollows.AsNoTracking()
            .CountAsync(follow => follow.FollowingId == authorId, cancellationToken);
        return new CreatorTotalsData(topicCount, viewCount, upvoteCount, bookmarkCount, answerCount, followerCount);
    }

    public async Task<IReadOnlyList<CreatorDayData>> GetDailyActivityAsync(
        string authorId,
        DateTimeOffset startUtc,
        DateTimeOffset endUtcExclusive,
        CancellationToken cancellationToken)
    {
        var topics = AuthorTopics(authorId);

        // Nhóm tại SQL theo ngày Việt Nam, chỉ tải tổng của từng ngày.
        var viewDays = await dbContext.TopicViews.AsNoTracking()
            .Where(view => topics.Any(topic => topic.Id == view.TopicId))
            .Where(view => view.FirstViewedAtUtc >= startUtc && view.FirstViewedAtUtc < endUtcExclusive)
            .GroupBy(view => view.FirstViewedAtUtc.AddHours(VietnamTime.OffsetHours).Date)
            .Select(group => new CreatorDayData(group.Key, group.Count(), 0, 0, 0, 0))
            .ToListAsync(cancellationToken);
        var upvoteDays = await ReceivedUpvotes(authorId)
            .Where(vote => vote.CreatedAtUtc >= startUtc && vote.CreatedAtUtc < endUtcExclusive)
            .GroupBy(vote => vote.CreatedAtUtc.AddHours(VietnamTime.OffsetHours).Date)
            .Select(group => new CreatorDayData(group.Key, 0, group.Count(), 0, 0, 0))
            .ToListAsync(cancellationToken);
        var bookmarkDays = await ReceivedBookmarks(authorId)
            .Where(bookmark => bookmark.CreatedAtUtc >= startUtc && bookmark.CreatedAtUtc < endUtcExclusive)
            .GroupBy(bookmark => bookmark.CreatedAtUtc.AddHours(VietnamTime.OffsetHours).Date)
            .Select(group => new CreatorDayData(group.Key, 0, 0, group.Count(), 0, 0))
            .ToListAsync(cancellationToken);
        var answerDays = await ReceivedAnswers(authorId)
            .Where(answer => answer.CreatedAtUtc >= startUtc && answer.CreatedAtUtc < endUtcExclusive)
            .GroupBy(answer => answer.CreatedAtUtc.AddHours(VietnamTime.OffsetHours).Date)
            .Select(group => new CreatorDayData(group.Key, 0, 0, 0, group.Count(), 0))
            .ToListAsync(cancellationToken);
        var followerDays = await dbContext.UserFollows.AsNoTracking()
            .Where(follow => follow.FollowingId == authorId)
            .Where(follow => follow.CreatedAtUtc >= startUtc && follow.CreatedAtUtc < endUtcExclusive)
            .GroupBy(follow => follow.CreatedAtUtc.AddHours(VietnamTime.OffsetHours).Date)
            .Select(group => new CreatorDayData(group.Key, 0, 0, 0, 0, group.Count()))
            .ToListAsync(cancellationToken);

        return viewDays.Concat(upvoteDays).Concat(bookmarkDays).Concat(answerDays).Concat(followerDays).ToList();
    }

    public async Task<CreatorTopicPage> GetTopicPageAsync(
        string authorId,
        DateTimeOffset periodStartUtc,
        DateTimeOffset scoreVisibleBeforeUtc,
        CreatorTopicSort sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var topics = AuthorTopics(authorId);
        var totalItems = await topics.CountAsync(cancellationToken);
        if (totalItems == 0)
        {
            return new CreatorTopicPage([], 0);
        }

        var publicAnswers = dbContext.Answers.Where(AnswerVisibility.IsPublic);
        var topicUpvotes = dbContext.UserVotes
            .Where(vote => vote.TargetType == VoteTargetType.Topic && vote.Value > 0);
        var rows = topics.Select(topic => new
        {
            topic.Id,
            topic.Title,
            topic.Type,
            PublishedAtUtc = topic.PublishedAtUtc!.Value,
            topic.ViewCount,
            PeriodViewCount = topic.Views.Count(view => view.FirstViewedAtUtc >= periodStartUtc),
            AnswerCount = publicAnswers.Count(answer => answer.TopicId == topic.Id && answer.AuthorId != topic.AuthorId),
            UpvoteCount = topic.PublishedAtUtc <= scoreVisibleBeforeUtc
                ? topicUpvotes.Count(vote => vote.TargetId == topic.Id)
                : 0,
            BookmarkCount = topic.Bookmarks.Count(bookmark => bookmark.UserId != topic.AuthorId),
        });

        var ordered = sort switch
        {
            CreatorTopicSort.Views => rows.OrderByDescending(row => row.PeriodViewCount).ThenByDescending(row => row.ViewCount),
            CreatorTopicSort.Answers => rows.OrderByDescending(row => row.AnswerCount),
            CreatorTopicSort.Upvotes => rows.OrderByDescending(row => row.UpvoteCount),
            CreatorTopicSort.Bookmarks => rows.OrderByDescending(row => row.BookmarkCount),
            _ => rows.OrderByDescending(row => row.PublishedAtUtc),
        };
        var items = await ordered
            .ThenByDescending(row => row.PublishedAtUtc)
            .ThenByDescending(row => row.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new CreatorTopicPage(
            items.Select(row => new CreatorTopicData(
                row.Id,
                row.Title,
                row.Type,
                row.PublishedAtUtc,
                row.PeriodViewCount,
                row.ViewCount,
                row.AnswerCount,
                row.UpvoteCount,
                row.BookmarkCount)).ToList(),
            totalItems);
    }

    private IQueryable<Topic> AuthorTopics(string authorId)
    {
        return dbContext.Topics.AsNoTracking()
            .Where(TopicVisibility.IsPublic)
            .Where(topic => topic.AuthorId == authorId);
    }

    // Bình chọn tốt trên bài và câu trả lời còn công khai, giống số trên trang cá nhân.
    private IQueryable<UserVote> ReceivedUpvotes(string authorId)
    {
        var topics = AuthorTopics(authorId);
        var answers = dbContext.Answers.AsNoTracking()
            .Where(AnswerVisibility.IsPublic)
            .WhereTopicIsPublic(answer => answer.Topic)
            .Where(answer => answer.AuthorId == authorId);
        return dbContext.UserVotes.AsNoTracking()
            .Where(vote => vote.Value > 0)
            .Where(vote =>
                (vote.TargetType == VoteTargetType.Topic && topics.Any(topic => topic.Id == vote.TargetId)) ||
                (vote.TargetType == VoteTargetType.Answer && answers.Any(answer => answer.Id == vote.TargetId)));
    }

    private IQueryable<TopicBookmark> ReceivedBookmarks(string authorId)
    {
        var topics = AuthorTopics(authorId);
        return dbContext.TopicBookmarks.AsNoTracking()
            .Where(bookmark => bookmark.UserId != authorId && topics.Any(topic => topic.Id == bookmark.TopicId));
    }

    // Câu trả lời và phản hồi của người khác trên bài của tác giả.
    private IQueryable<Answer> ReceivedAnswers(string authorId)
    {
        var topics = AuthorTopics(authorId);
        return dbContext.Answers.AsNoTracking()
            .Where(AnswerVisibility.IsPublic)
            .Where(answer => answer.AuthorId != authorId && topics.Any(topic => topic.Id == answer.TopicId));
    }
}
