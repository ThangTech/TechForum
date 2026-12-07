using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class AuthorSuggestionServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);
    private static readonly Guid React = TestIds.Id(1);
    private static readonly Guid Docker = TestIds.Id(2);
    private static readonly Guid Java = TestIds.Id(3);

    [Fact]
    public void WeighTags_AddsSkillsLikedAndReadTopics()
    {
        var interests = new ViewerInterestData(
            [React],
            new Dictionary<Guid, int> { [React] = 2, [Docker] = 1 },
            new Dictionary<Guid, int> { [Docker] = 1, [Java] = 1 },
            new Dictionary<string, int>());

        var weights = AuthorSuggestionService.WeighTags(interests);

        Assert.Equal(5, weights[React]);   // 3 + 1 × 2
        Assert.Equal(3, weights[Docker]);  // 1 × 1 + 1 × 2
        Assert.Equal(2, weights[Java]);    // 1 × 2
    }

    [Fact]
    public void WeighTags_KeepsOnlyTheTenStrongestTags()
    {
        var read = Enumerable.Range(1, 12).ToDictionary(TestIds.Id, number => number);
        var interests = new ViewerInterestData([], read, new Dictionary<Guid, int>(), new Dictionary<string, int>());

        var weights = AuthorSuggestionService.WeighTags(interests);

        Assert.Equal(AuthorSuggestionService.MaxInterestTags, weights.Count);
        Assert.DoesNotContain(TestIds.Id(1), weights.Keys);
        Assert.DoesNotContain(TestIds.Id(2), weights.Keys);
    }

    [Fact]
    public async Task GetAsync_ForAGuest_GivesPopularAuthorsOfTheMonthThenOfAllTime()
    {
        var ranking = new FakeRankingService
        {
            ByPeriod = { ["month"] = ["a", "locked"], ["all"] = ["a", "b", "c"] },
        };
        var repository = new FakeRepository { Unavailable = new HashSet<string> { "locked" } };

        var result = await CreateService(repository, ranking).GetAsync(null, 3, CancellationToken.None);

        Assert.Equal(["a", "b", "c"], result.Select(item => item.Id));
        Assert.Equal(["Nổi bật trong tháng", "Tác giả nổi bật", "Tác giả nổi bật"], result.Select(item => item.Reason));
        Assert.False(repository.AskedForInterests);
    }

    [Fact]
    public async Task GetAsync_ForAMember_RanksByInterestAndSkipsSelfAndFollowedAuthors()
    {
        var repository = new FakeRepository
        {
            Interests = new ViewerInterestData(
                [React],
                new Dictionary<Guid, int> { [React] = 2 },
                new Dictionary<Guid, int>(),
                new Dictionary<string, int> { ["reader-favourite"] = 3 }),
            AuthorTags =
            [
                new AuthorTagData("react-writer", React, "React", 4),   // 5 × 4 = 20
                new AuthorTagData("viewer", React, "React", 9),         // chính mình
                new AuthorTagData("followed", React, "React", 9),       // đã theo dõi
            ],
            Unavailable = new HashSet<string> { "followed" },
        };
        var ranking = new FakeRankingService { ByPeriod = { ["month"] = ["react-writer", "popular"] } };

        var result = await CreateService(repository, ranking).GetAsync("viewer", 5, CancellationToken.None);

        // reader-favourite: 3 bài đã đọc × 3 = 9.
        Assert.Equal(["react-writer", "reader-favourite", "popular"], result.Select(item => item.Id));
        Assert.Equal("Viết về #React", result[0].Reason);
        Assert.Equal("Bạn đã đọc 3 bài của họ", result[1].Reason);
        Assert.Equal("Nổi bật trong tháng", result[2].Reason);
    }

    [Fact]
    public async Task GetAsync_ReadsTheHistoryOfTheMemberForNinetyDays()
    {
        var repository = new FakeRepository();

        await CreateService(repository, new FakeRankingService()).GetAsync("viewer", 3, CancellationToken.None);

        Assert.Equal(VisitorKeys.Hash("user:viewer"), repository.LastKeyHash);
        Assert.Equal(Now.AddDays(-90), repository.LastReadSince);
    }

    [Fact]
    public async Task GetAsync_WithEnoughInterestPicks_DoesNotAskTheRanking()
    {
        var repository = new FakeRepository
        {
            Interests = new ViewerInterestData([React], new Dictionary<Guid, int>(), new Dictionary<Guid, int>(), new Dictionary<string, int>()),
            AuthorTags = [new AuthorTagData("a", React, "React", 1), new AuthorTagData("b", React, "React", 2)],
        };
        var ranking = new FakeRankingService();

        var result = await CreateService(repository, ranking).GetAsync("viewer", 2, CancellationToken.None);

        Assert.Equal(["b", "a"], result.Select(item => item.Id));
        Assert.Empty(ranking.AskedPeriods);
    }

    [Fact]
    public async Task GetAsync_NamesTheTwoStrongestTags()
    {
        var repository = new FakeRepository
        {
            Interests = new ViewerInterestData(
                [React, Docker, Java],
                new Dictionary<Guid, int> { [Docker] = 3 },
                new Dictionary<Guid, int>(),
                new Dictionary<string, int>()),
            AuthorTags =
            [
                new AuthorTagData("a", React, "React", 1),
                new AuthorTagData("a", Docker, "Docker", 1),
                new AuthorTagData("a", Java, "Java", 1),
            ],
        };

        var result = await CreateService(repository, new FakeRankingService()).GetAsync("viewer", 1, CancellationToken.None);

        Assert.Equal("Viết về #Docker, #Java", Assert.Single(result).Reason);
    }

    [Fact]
    public async Task GetAsync_NeverShowsANegativeReputationAndSkipsMissingAccounts()
    {
        var repository = new FakeRepository { Reputations = { ["a"] = -3 }, Missing = { "gone" } };
        var ranking = new FakeRankingService { ByPeriod = { ["month"] = ["gone", "a"] } };

        var result = await CreateService(repository, ranking).GetAsync(null, 5, CancellationToken.None);

        var suggestion = Assert.Single(result);
        Assert.Equal("a", suggestion.Id);
        Assert.Equal(0, suggestion.Reputation);
    }

    private static AuthorSuggestionService CreateService(FakeRepository repository, FakeRankingService ranking) =>
        new(repository, ranking, new FixedTimeProvider(), FixedLanguageText.Vietnamese);

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class FakeRepository : IAuthorSuggestionRepository
    {
        public ViewerInterestData Interests { get; init; } = new([], new Dictionary<Guid, int>(), new Dictionary<Guid, int>(), new Dictionary<string, int>());
        public IReadOnlyList<AuthorTagData> AuthorTags { get; init; } = [];
        public IReadOnlySet<string> Unavailable { get; init; } = new HashSet<string>();
        public Dictionary<string, int> Reputations { get; } = [];
        public HashSet<string> Missing { get; } = [];

        public bool AskedForInterests { get; private set; }
        public string? LastKeyHash { get; private set; }
        public DateTimeOffset? LastReadSince { get; private set; }

        public Task<ViewerInterestData> GetInterestsAsync(string viewerId, string viewerKeyHash, DateTimeOffset readSinceUtc, CancellationToken cancellationToken)
        {
            AskedForInterests = true;
            LastKeyHash = viewerKeyHash;
            LastReadSince = readSinceUtc;
            return Task.FromResult(Interests);
        }

        public Task<IReadOnlyList<AuthorTagData>> GetAuthorTagCountsAsync(IReadOnlyCollection<Guid> tagIds, CancellationToken cancellationToken)
        {
            IReadOnlyList<AuthorTagData> rows = AuthorTags.Where(row => tagIds.Contains(row.TagId)).ToList();
            return Task.FromResult(rows);
        }

        public Task<IReadOnlySet<string>> GetUnavailableIdsAsync(string? viewerId, DateTimeOffset nowUtc, CancellationToken cancellationToken) =>
            Task.FromResult(Unavailable);

        public Task<IReadOnlyList<SuggestedAuthorData>> GetAuthorsAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken)
        {
            IReadOnlyList<SuggestedAuthorData> authors = userIds
                .Where(id => !Missing.Contains(id))
                .Select(id => new SuggestedAuthorData(id, $"Thành viên {id}", null, null, Reputations.GetValueOrDefault(id, 4), 1))
                .ToList();
            return Task.FromResult(authors);
        }
    }

    private sealed class FakeRankingService : IRankingService
    {
        public Dictionary<string, string[]> ByPeriod { get; } = [];
        public List<string> AskedPeriods { get; } = [];

        public Task<RankingDto<RankedTopicDto>> GetTopicsAsync(TopicRankingQuery query, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<RankingDto<RankedAuthorDto>> GetAuthorsAsync(RankingQuery query, CancellationToken cancellationToken)
        {
            var period = query.Period ?? "week";
            AskedPeriods.Add(period);
            var items = ByPeriod.GetValueOrDefault(period, [])
                .Select((id, index) => new RankedAuthorDto(index + 1, id, id, null, null, 10, 0, 0))
                .ToList();
            return Task.FromResult(new RankingDto<RankedAuthorDto>(period, Now, items));
        }
    }
}
