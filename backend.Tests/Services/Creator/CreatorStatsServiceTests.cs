using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class CreatorStatsServiceTests
{
    // 18:30 UTC ngày 6/12 đã là 1:30 sáng 7/12 giờ Việt Nam.
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 18, 30, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetOverviewAsync_UsesVietnamDaysAndFillsQuietDays()
    {
        var repository = new FakeCreatorStatsRepository();

        var result = await CreateService(repository).GetOverviewAsync("author", 7, CancellationToken.None);

        Assert.Equal(7, result.Days);
        Assert.Equal(new DateOnly(2026, 12, 1), result.StartDate);
        Assert.Equal(new DateOnly(2026, 12, 7), result.EndDate);
        Assert.Equal("Asia/Ho_Chi_Minh", result.TimeZone);
        Assert.Equal(7, result.Series.Count);
        Assert.All(result.Series, day => Assert.Equal(0, day.ViewCount));
        // Đếm từ đầu kỳ trước (24/11) tới hết hôm nay, theo 0 giờ Việt Nam.
        Assert.Equal(new DateTimeOffset(2026, 11, 23, 17, 0, 0, TimeSpan.Zero), repository.StartUtc);
        Assert.Equal(new DateTimeOffset(2026, 12, 7, 17, 0, 0, TimeSpan.Zero), repository.EndUtcExclusive);
        Assert.Equal("author", repository.AuthorId);
    }

    [Fact]
    public async Task GetOverviewAsync_AddsUpTheSameDayAndComparesWithThePreviousPeriod()
    {
        var repository = new FakeCreatorStatsRepository
        {
            Totals = new CreatorTotalsData(TopicCount: 4, ViewCount: 120, UpvoteCount: 9, BookmarkCount: 3, AnswerCount: 6, FollowerCount: 2),
            Activity =
            [
                Day(2026, 12, 7, views: 5),
                Day(2026, 12, 7, upvotes: 2),
                Day(2026, 12, 3, followers: 1),
                Day(2026, 11, 30, views: 4),
                Day(2026, 11, 24, bookmarks: 1),
            ],
        };

        var result = await CreateService(repository).GetOverviewAsync("author", 7, CancellationToken.None);

        Assert.Equal(new CreatorDayDto(new DateOnly(2026, 12, 7), 5, 2, 0, 0, 0), result.Series[^1]);
        Assert.Equal(1, result.Series[2].FollowerCount);
        Assert.Equal(new CreatorMetricsDto(5, 2, 0, 0, 1), result.Period);
        Assert.Equal(new CreatorMetricsDto(4, 0, 1, 0, 0), result.PreviousPeriod);
        Assert.Equal(new CreatorMetricsDto(120, 9, 3, 6, 2), result.Totals);
        Assert.Equal(4, result.TopicCount);
    }

    [Fact]
    public async Task GetTopicsAsync_HidesTheScoreOfNewTopicsAndAsksForThePeriod()
    {
        var repository = new FakeCreatorStatsRepository
        {
            TopicPage = new CreatorTopicPage(
            [
                Topic(1, Now.AddHours(-3), upvotes: 4),
                Topic(2, Now.AddHours(-1), upvotes: 3),
            ], TotalItems: 11),
        };
        var query = new CreatorTopicQuery { Days = 7, Sort = "Views", Page = 2, PageSize = 10 };

        var result = await CreateService(repository).GetTopicsAsync("author", query, CancellationToken.None);

        Assert.Equal(CreatorTopicSort.Views, repository.Sort);
        Assert.Equal(new DateTimeOffset(2026, 11, 30, 17, 0, 0, TimeSpan.Zero), repository.PeriodStartUtc);
        Assert.Equal(Now.AddHours(-ReputationRules.ScoreHiddenHours), repository.ScoreVisibleBeforeUtc);
        Assert.Equal((2, 10), (repository.Page, repository.PageSize));
        Assert.Equal((4, false), (result.Items[0].UpvoteCount, result.Items[0].ScoreHidden));
        Assert.Equal((0, true), (result.Items[1].UpvoteCount, result.Items[1].ScoreHidden));
        Assert.Equal("Question", result.Items[0].Type);
        Assert.Equal((2, 10, 11, 2), (result.Page, result.PageSize, result.TotalItems, result.TotalPages));
    }

    [Fact]
    public async Task GetTopicsAsync_ShowsTheNewestFirstByDefault()
    {
        var repository = new FakeCreatorStatsRepository();

        var result = await CreateService(repository).GetTopicsAsync("author", new CreatorTopicQuery(), CancellationToken.None);

        Assert.Equal(CreatorTopicSort.Newest, repository.Sort);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalPages);
    }

    private static CreatorStatsService CreateService(FakeCreatorStatsRepository repository) =>
        new(repository, new FixedTimeProvider());

    private static CreatorDayData Day(
        int year,
        int month,
        int day,
        int views = 0,
        int upvotes = 0,
        int bookmarks = 0,
        int answers = 0,
        int followers = 0) =>
        new(new DateTime(year, month, day), views, upvotes, bookmarks, answers, followers);

    private static CreatorTopicData Topic(int id, DateTimeOffset publishedAtUtc, int upvotes) =>
        new(TestIds.Id(id), $"Bài {id}", TopicType.Question, publishedAtUtc, 1, 10, 2, upvotes, 1);

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class FakeCreatorStatsRepository : ICreatorStatsRepository
    {
        public CreatorTotalsData Totals { get; init; } = new(0, 0, 0, 0, 0, 0);
        public IReadOnlyList<CreatorDayData> Activity { get; init; } = [];
        public CreatorTopicPage TopicPage { get; init; } = new([], 0);

        public string? AuthorId { get; private set; }
        public DateTimeOffset StartUtc { get; private set; }
        public DateTimeOffset EndUtcExclusive { get; private set; }
        public DateTimeOffset PeriodStartUtc { get; private set; }
        public DateTimeOffset ScoreVisibleBeforeUtc { get; private set; }
        public CreatorTopicSort Sort { get; private set; }
        public int Page { get; private set; }
        public int PageSize { get; private set; }

        public Task<CreatorTotalsData> GetTotalsAsync(string authorId, CancellationToken cancellationToken)
        {
            return Task.FromResult(Totals);
        }

        public Task<IReadOnlyList<CreatorDayData>> GetDailyActivityAsync(
            string authorId,
            DateTimeOffset startUtc,
            DateTimeOffset endUtcExclusive,
            CancellationToken cancellationToken)
        {
            AuthorId = authorId;
            StartUtc = startUtc;
            EndUtcExclusive = endUtcExclusive;
            return Task.FromResult(Activity);
        }

        public Task<CreatorTopicPage> GetTopicPageAsync(
            string authorId,
            DateTimeOffset periodStartUtc,
            DateTimeOffset scoreVisibleBeforeUtc,
            CreatorTopicSort sort,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            AuthorId = authorId;
            PeriodStartUtc = periodStartUtc;
            ScoreVisibleBeforeUtc = scoreVisibleBeforeUtc;
            Sort = sort;
            Page = page;
            PageSize = pageSize;
            return Task.FromResult(TopicPage);
        }
    }
}
