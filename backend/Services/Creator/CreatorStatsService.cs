using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;

namespace TechForum.Api.Services;

// Trung tâm sáng tác: số liệu nội dung của chính tác giả theo ngày Việt Nam.
public sealed class CreatorStatsService : ICreatorStatsService
{
    private readonly ICreatorStatsRepository repository;
    private readonly TimeProvider timeProvider;

    public CreatorStatsService(ICreatorStatsRepository repository, TimeProvider timeProvider)
    {
        this.repository = repository;
        this.timeProvider = timeProvider;
    }

    public async Task<CreatorOverviewDto> GetOverviewAsync(string authorId, int days, CancellationToken cancellationToken)
    {
        var today = VietnamTime.Today(timeProvider.GetUtcNow());
        var start = today.AddDays(1 - days);
        // Lấy luôn khoảng liền trước để so sánh, trong cùng một lần đếm.
        var previousStart = start.AddDays(-days);

        var totals = await repository.GetTotalsAsync(authorId, cancellationToken);
        var activity = await repository.GetDailyActivityAsync(
            authorId,
            VietnamTime.StartOfDayUtc(previousStart),
            VietnamTime.StartOfDayUtc(today.AddDays(1)),
            cancellationToken);
        var byDate = activity
            .GroupBy(point => DateOnly.FromDateTime(point.Date))
            .ToDictionary(group => group.Key, group => new CreatorDayDto(
                group.Key,
                group.Sum(point => point.ViewCount),
                group.Sum(point => point.UpvoteCount),
                group.Sum(point => point.BookmarkCount),
                group.Sum(point => point.AnswerCount),
                group.Sum(point => point.FollowerCount)));

        // Ngày không có hoạt động vẫn có điểm 0 để biểu đồ liền mạch.
        var series = new List<CreatorDayDto>();
        for (var date = start; date <= today; date = date.AddDays(1))
        {
            series.Add(byDate.GetValueOrDefault(date) ?? new CreatorDayDto(date, 0, 0, 0, 0, 0));
        }
        var previousDays = byDate.Values.Where(day => day.Date >= previousStart && day.Date < start);

        return new CreatorOverviewDto(
            days,
            start,
            today,
            VietnamTime.TimeZoneId,
            totals.TopicCount,
            new CreatorMetricsDto(
                totals.ViewCount, totals.UpvoteCount, totals.BookmarkCount, totals.AnswerCount, totals.FollowerCount),
            Sum(series),
            Sum(previousDays),
            series);
    }

    public async Task<PagedResultDto<CreatorTopicDto>> GetTopicsAsync(
        string authorId,
        CreatorTopicQuery query,
        CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var periodStart = VietnamTime.StartOfDayUtc(VietnamTime.Today(now).AddDays(1 - query.Days));
        var sort = Enum.TryParse<CreatorTopicSort>(query.Sort, ignoreCase: true, out var parsed)
            ? parsed
            : CreatorTopicSort.Newest;

        var page = await repository.GetTopicPageAsync(
            authorId,
            periodStart,
            now.AddHours(-ReputationRules.ScoreHiddenHours),
            sort,
            query.Page,
            query.PageSize,
            cancellationToken);
        var items = page.Items
            .Select(topic =>
            {
                var scoreHidden = ReputationRules.IsScoreHidden(topic.PublishedAtUtc, now);
                return new CreatorTopicDto(
                    topic.Id,
                    topic.Title,
                    topic.Type.ToString(),
                    topic.PublishedAtUtc,
                    topic.PeriodViewCount,
                    topic.ViewCount,
                    topic.AnswerCount,
                    scoreHidden ? 0 : topic.UpvoteCount,
                    topic.BookmarkCount,
                    scoreHidden);
            })
            .ToList();
        return new PagedResultDto<CreatorTopicDto>(
            items,
            query.Page,
            query.PageSize,
            page.TotalItems,
            (int)Math.Ceiling(page.TotalItems / (double)query.PageSize));
    }

    private static CreatorMetricsDto Sum(IEnumerable<CreatorDayDto> days)
    {
        var list = days.ToList();
        return new CreatorMetricsDto(
            list.Sum(day => day.ViewCount),
            list.Sum(day => day.UpvoteCount),
            list.Sum(day => day.BookmarkCount),
            list.Sum(day => day.AnswerCount),
            list.Sum(day => day.FollowerCount));
    }
}
