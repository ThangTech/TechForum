using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Localization;

namespace TechForum.Api.Services;

// Gợi ý tác giả nên theo dõi.
// 1. Thẻ bạn quan tâm: kỹ năng tự chọn, thẻ của bài đã lưu hoặc bình chọn tốt, thẻ của bài đã đọc trong 90 ngày.
// 2. Tác giả hợp nhất là người viết nhiều bài có các thẻ đó, hoặc người bạn đã đọc nhiều bài.
// 3. Khách, hoặc thành viên chưa đủ dữ liệu: thêm tác giả nổi bật trong tháng, rồi nổi bật mọi lúc (bảng xếp hạng).
// Không gợi ý chính mình, người đã theo dõi và tài khoản bị khóa.
public sealed class AuthorSuggestionService : IAuthorSuggestionService
{
    public const int SkillPoints = 3;
    public const int LikedTopicPoints = 2;
    public const int ReadTopicPoints = 1;
    public const int ReadAuthorPoints = 3;
    public const int MaxInterestTags = 10;
    public const int ReadHistoryDays = 90;
    // Số tác giả nổi bật lấy từ bảng xếp hạng; lấy dư vì một số người đã có trong danh sách hoặc đã được theo dõi.
    private const int PopularPoolSize = 50;

    private static readonly (string Period, string Reason)[] PopularSources =
    [
        ("month", "Nổi bật trong tháng"),
        ("all", "Tác giả nổi bật"),
    ];

    private readonly IAuthorSuggestionRepository repository;
    private readonly IRankingService rankingService;
    private readonly TimeProvider timeProvider;
    private readonly ITextLocalizer text;

    public AuthorSuggestionService(
        IAuthorSuggestionRepository repository,
        IRankingService rankingService,
        TimeProvider timeProvider,
        ITextLocalizer text)
    {
        this.repository = repository;
        this.rankingService = rankingService;
        this.timeProvider = timeProvider;
        this.text = text;
    }

    public async Task<IReadOnlyList<AuthorSuggestionDto>> GetAsync(
        string? viewerId,
        int limit,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var skippedIds = new HashSet<string>(await repository.GetUnavailableIdsAsync(viewerId, now, cancellationToken));
        if (viewerId is not null)
        {
            skippedIds.Add(viewerId);
        }

        var picks = viewerId is null
            ? new List<SuggestionPick>()
            : await GetInterestPicksAsync(viewerId, now, skippedIds, cancellationToken);
        if (picks.Count < limit)
        {
            await AddPopularPicksAsync(picks, skippedIds, limit, cancellationToken);
        }

        var chosen = picks.Take(limit).ToList();
        var authors = (await repository.GetAuthorsAsync(chosen.Select(pick => pick.AuthorId).ToList(), cancellationToken))
            .ToDictionary(author => author.Id);
        var suggestions = new List<AuthorSuggestionDto>();
        foreach (var pick in chosen)
        {
            if (!authors.TryGetValue(pick.AuthorId, out var author))
            {
                continue;
            }

            suggestions.Add(new AuthorSuggestionDto(
                author.Id,
                author.DisplayName,
                author.AvatarUrl,
                author.Bio,
                ReputationRules.ForDisplay(author.Reputation),
                author.FollowerCount,
                text.Text(pick.Reason)));
        }

        return suggestions;
    }

    // Điểm mỗi thẻ: kỹ năng tự chọn 3, mỗi bài đã lưu hoặc bình chọn tốt 2, mỗi bài đã đọc 1. Giữ 10 thẻ cao điểm nhất.
    public static IReadOnlyDictionary<Guid, int> WeighTags(ViewerInterestData interests)
    {
        var weights = new Dictionary<Guid, int>();
        foreach (var tagId in interests.SkillTagIds)
        {
            weights[tagId] = weights.GetValueOrDefault(tagId) + SkillPoints;
        }
        foreach (var (tagId, count) in interests.LikedTagCounts)
        {
            weights[tagId] = weights.GetValueOrDefault(tagId) + count * LikedTopicPoints;
        }
        foreach (var (tagId, count) in interests.ReadTagCounts)
        {
            weights[tagId] = weights.GetValueOrDefault(tagId) + count * ReadTopicPoints;
        }

        return weights
            .OrderByDescending(item => item.Value)
            .ThenBy(item => item.Key)
            .Take(MaxInterestTags)
            .ToDictionary(item => item.Key, item => item.Value);
    }

    // Điểm hợp của tác giả = tổng (điểm thẻ × số bài công khai của họ có thẻ đó) + 3 × số bài của họ bạn đã đọc.
    private async Task<List<SuggestionPick>> GetInterestPicksAsync(
        string viewerId,
        DateTimeOffset now,
        IReadOnlySet<string> skippedIds,
        CancellationToken cancellationToken)
    {
        var interests = await repository.GetInterestsAsync(
            viewerId,
            VisitorKeys.Hash(VisitorKeys.ForUser(viewerId)),
            now.AddDays(-ReadHistoryDays),
            cancellationToken);
        var tagWeights = WeighTags(interests);
        var authorTags = await repository.GetAuthorTagCountsAsync(tagWeights.Keys.ToList(), cancellationToken);
        var tagsByAuthor = authorTags
            .GroupBy(item => item.AuthorId)
            .ToDictionary(group => group.Key, group => group.ToList());

        return tagsByAuthor.Keys
            .Union(interests.ReadCountsByAuthor.Keys)
            .Where(authorId => !skippedIds.Contains(authorId))
            .Select(authorId =>
            {
                var tags = tagsByAuthor.GetValueOrDefault(authorId) ?? [];
                var readCount = interests.ReadCountsByAuthor.GetValueOrDefault(authorId);
                var score = tags.Sum(tag => tagWeights[tag.TagId] * tag.TopicCount) + readCount * ReadAuthorPoints;
                return new { AuthorId = authorId, Score = score, Reason = DescribeInterest(readCount, tags, tagWeights) };
            })
            .Where(item => item.Score > 0)
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.AuthorId, StringComparer.Ordinal)
            .Select(item => new SuggestionPick(item.AuthorId, item.Reason))
            .ToList();
    }

    private async Task AddPopularPicksAsync(
        List<SuggestionPick> picks,
        IReadOnlySet<string> skippedIds,
        int limit,
        CancellationToken cancellationToken)
    {
        foreach (var (period, reason) in PopularSources)
        {
            if (picks.Count >= limit)
            {
                return;
            }

            var ranking = await rankingService.GetAuthorsAsync(
                new RankingQuery { Period = period, Limit = PopularPoolSize },
                cancellationToken);
            foreach (var author in ranking.Items)
            {
                if (skippedIds.Contains(author.Id) || picks.Any(pick => pick.AuthorId == author.Id))
                {
                    continue;
                }
                picks.Add(new SuggestionPick(author.Id, reason));
            }
        }
    }

    // Lý do hiện dưới tên: đã đọc nhiều bài của họ, hoặc hai thẻ hợp nhất.
    private static string DescribeInterest(
        int readCount,
        IReadOnlyList<AuthorTagData> tags,
        IReadOnlyDictionary<Guid, int> tagWeights)
    {
        if (readCount >= 2)
        {
            return $"Bạn đã đọc {readCount} bài của họ";
        }

        var topTags = tags
            .OrderByDescending(tag => tagWeights[tag.TagId] * tag.TopicCount)
            .ThenBy(tag => tag.TagName, StringComparer.Ordinal)
            .Take(2)
            .Select(tag => $"#{tag.TagName}")
            .ToList();
        return topTags.Count > 0 ? $"Viết về {string.Join(", ", topTags)}" : "Bạn đã đọc bài của họ";
    }

    private sealed record SuggestionPick(string AuthorId, string Reason);
}
