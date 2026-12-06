using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class RankingServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetTopicsAsync_RanksByHeatAndSkipsTopicsWithoutActivity()
    {
        var repository = new FakeRankingRepository
        {
            Activity =
            [
                Activity(1, "a", views: 5, bookmarks: 1),             // 5 + 10 = 15
                Activity(2, "b", views: 30),                          // 30
                Activity(3, "a", upvotes: 2, answers: 1),             // 20 + 5 = 25
                Activity(4, "c"),                                     // 0: không lên bảng
            ],
        };
        var service = CreateService(repository);

        var result = await service.GetTopicsAsync(new TopicRankingQuery { Limit = 2 }, CancellationToken.None);

        Assert.Equal("week", result.Period);
        Assert.Equal(Now, result.GeneratedAtUtc);
        Assert.Equal([TestIds.Id(2), TestIds.Id(3)], result.Items.Select(item => item.Id));
        Assert.Equal([1, 2], result.Items.Select(item => item.Rank));
        Assert.Equal([30, 25], result.Items.Select(item => item.Heat));
        Assert.Equal("Question", result.Items[1].Type);
        Assert.Equal(1, result.Items[1].AnswerCount);
    }

    [Fact]
    public async Task GetTopicsAsync_AsksForThePeriodAndHidesNewScores()
    {
        var repository = new FakeRankingRepository();
        var service = CreateService(repository);
        var categoryId = TestIds.Id(9);

        await service.GetTopicsAsync(new TopicRankingQuery { Period = "Day", CategoryId = categoryId }, CancellationToken.None);

        Assert.Equal(Now.AddDays(-1), repository.LastSince);
        Assert.Equal(Now.AddHours(-ReputationRules.ScoreHiddenHours), repository.LastScoreVisibleBefore);
        Assert.Equal(categoryId, repository.LastCategoryId);
    }

    [Fact]
    public async Task GetTopicsAsync_AllTimeHasNoStartDate()
    {
        var repository = new FakeRankingRepository();

        var result = await CreateService(repository).GetTopicsAsync(new TopicRankingQuery { Period = "all" }, CancellationToken.None);

        Assert.Equal("all", result.Period);
        Assert.Null(repository.LastSince);
    }

    [Fact]
    public async Task GetTopicsAsync_EqualHeatPutsTheNewerTopicFirst()
    {
        var repository = new FakeRankingRepository
        {
            Activity =
            [
                Activity(1, "a", views: 10, publishedDaysAgo: 3),
                Activity(2, "a", views: 10, publishedDaysAgo: 1),
            ],
        };

        var result = await CreateService(repository).GetTopicsAsync(new TopicRankingQuery(), CancellationToken.None);

        Assert.Equal([TestIds.Id(2), TestIds.Id(1)], result.Items.Select(item => item.Id));
    }

    [Fact]
    public async Task GetTopicsAsync_TopicGoneBetweenQueries_KeepsTheRanksInOrder()
    {
        var repository = new FakeRankingRepository
        {
            Activity = [Activity(1, "a", views: 30), Activity(2, "a", views: 20), Activity(3, "a", views: 10)],
            MissingTopicIds = [TestIds.Id(2)],
        };

        var result = await CreateService(repository).GetTopicsAsync(new TopicRankingQuery(), CancellationToken.None);

        Assert.Equal([TestIds.Id(1), TestIds.Id(3)], result.Items.Select(item => item.Id));
        Assert.Equal([1, 2], result.Items.Select(item => item.Rank));
    }

    [Fact]
    public async Task GetAuthorsAsync_AddsTopicHeatAndAnswerUpvotesAndLeavesOutLockedAccounts()
    {
        var repository = new FakeRankingRepository
        {
            Activity =
            [
                Activity(1, "a", views: 12),
                Activity(2, "a", bookmarks: 1),
                Activity(3, "locked", views: 500),
            ],
            AnswerUpvotes = new Dictionary<string, int> { ["b"] = 3, ["a"] = 1 },
            LockedIds = new HashSet<string> { "locked" },
        };

        var result = await CreateService(repository).GetAuthorsAsync(new RankingQuery(), CancellationToken.None);

        // a: 12 + 10 + 1 × 10 = 32; b: 3 × 10 = 30.
        Assert.Equal(["a", "b"], result.Items.Select(item => item.Id));
        Assert.Equal([32, 30], result.Items.Select(item => item.Heat));
        Assert.Equal([1, 2], result.Items.Select(item => item.Rank));
        Assert.Null(repository.LastCategoryId);
    }

    [Fact]
    public async Task GetAuthorsAsync_NeverShowsANegativeReputation()
    {
        var repository = new FakeRankingRepository
        {
            Activity = [Activity(1, "a", views: 3)],
            Reputations = new Dictionary<string, int> { ["a"] = -4 },
        };

        var result = await CreateService(repository).GetAuthorsAsync(new RankingQuery(), CancellationToken.None);

        Assert.Equal(0, Assert.Single(result.Items).Reputation);
    }

    private static RankingService CreateService(FakeRankingRepository repository) => new(repository, new FixedTimeProvider());

    private static TopicActivityData Activity(
        int id,
        string authorId,
        int views = 0,
        int upvotes = 0,
        int bookmarks = 0,
        int answers = 0,
        int publishedDaysAgo = 2)
    {
        return new TopicActivityData(TestIds.Id(id), authorId, Now.AddDays(-publishedDaysAgo), views, upvotes, bookmarks, answers);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class FakeRankingRepository : IRankingRepository
    {
        public IReadOnlyList<TopicActivityData> Activity { get; init; } = [];
        public IReadOnlyDictionary<string, int> AnswerUpvotes { get; init; } = new Dictionary<string, int>();
        public IReadOnlySet<string> LockedIds { get; init; } = new HashSet<string>();
        public IReadOnlyCollection<Guid> MissingTopicIds { get; init; } = [];
        public IReadOnlyDictionary<string, int> Reputations { get; init; } = new Dictionary<string, int>();

        public DateTimeOffset? LastSince { get; private set; }
        public DateTimeOffset LastScoreVisibleBefore { get; private set; }
        public Guid? LastCategoryId { get; private set; }

        public Task<IReadOnlyList<TopicActivityData>> GetTopicActivityAsync(
            DateTimeOffset? sinceUtc,
            DateTimeOffset scoreVisibleBeforeUtc,
            Guid? categoryId,
            CancellationToken cancellationToken)
        {
            LastSince = sinceUtc;
            LastScoreVisibleBefore = scoreVisibleBeforeUtc;
            LastCategoryId = categoryId;
            return Task.FromResult(Activity);
        }

        public Task<IReadOnlyDictionary<string, int>> GetAnswerUpvotesByAuthorAsync(
            DateTimeOffset? sinceUtc,
            DateTimeOffset scoreVisibleBeforeUtc,
            CancellationToken cancellationToken) => Task.FromResult(AnswerUpvotes);

        public Task<IReadOnlySet<string>> GetLockedUserIdsAsync(DateTimeOffset nowUtc, CancellationToken cancellationToken) =>
            Task.FromResult(LockedIds);

        public Task<IReadOnlyList<RankedTopicData>> GetTopicsAsync(IReadOnlyCollection<Guid> topicIds, CancellationToken cancellationToken)
        {
            IReadOnlyList<RankedTopicData> topics = topicIds
                .Where(id => !MissingTopicIds.Contains(id))
                .Select(id => new RankedTopicData(
                    id,
                    $"Bài {id}",
                    id == TestIds.Id(3) ? TopicType.Question : TopicType.Article,
                    TestIds.Id(9),
                    "Lập trình",
                    "lap-trinh",
                    "a",
                    "Tác giả A"))
                .ToList();
            return Task.FromResult(topics);
        }

        public Task<IReadOnlyList<RankedAuthorData>> GetAuthorsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken)
        {
            IReadOnlyList<RankedAuthorData> authors = userIds
                .Select(id => new RankedAuthorData(id, $"Thành viên {id}", null, null, Reputations.GetValueOrDefault(id, 7), 2))
                .ToList();
            return Task.FromResult(authors);
        }
    }
}
