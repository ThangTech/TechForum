using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

public class CreatorRangeQuery
{
    // Số ngày gần nhất tính cả hôm nay (giờ Việt Nam).
    [AllowedValues(7, 30, 90, ErrorMessage = "Khoảng thống kê chỉ hỗ trợ 7, 30 hoặc 90 ngày.")]
    public int Days { get; init; } = 30;
}

public sealed class CreatorTopicQuery : CreatorRangeQuery
{
    // Bỏ trống là mới nhất.
    [RegularExpression("(?i)^(newest|views|answers|upvotes|bookmarks)$",
        ErrorMessage = "Cách sắp xếp chỉ hỗ trợ 'newest', 'views', 'answers', 'upvotes' hoặc 'bookmarks'.")]
    public string? Sort { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Trang phải lớn hơn hoặc bằng 1.")]
    public int Page { get; init; } = 1;

    [Range(1, 50, ErrorMessage = "Số phần tử mỗi trang phải từ 1 đến 50.")]
    public int PageSize { get; init; } = 10;
}

// Lượt đọc, bình chọn tốt nhận được, lượt lưu và câu trả lời của người khác, người theo dõi mới.
public sealed record CreatorMetricsDto(
    int ViewCount,
    int UpvoteCount,
    int BookmarkCount,
    int AnswerCount,
    int FollowerCount);

public sealed record CreatorDayDto(
    DateOnly Date,
    int ViewCount,
    int UpvoteCount,
    int BookmarkCount,
    int AnswerCount,
    int FollowerCount);

// Totals là tổng tới nay; Period là khoảng đã chọn; PreviousPeriod là khoảng liền trước cùng độ dài, để so sánh.
public sealed record CreatorOverviewDto(
    int Days,
    DateOnly StartDate,
    DateOnly EndDate,
    string TimeZone,
    int TopicCount,
    CreatorMetricsDto Totals,
    CreatorMetricsDto Period,
    CreatorMetricsDto PreviousPeriod,
    IReadOnlyList<CreatorDayDto> Series);

// PeriodViewCount là lượt đọc trong khoảng đã chọn, các số còn lại là tổng của bài.
// UpvoteCount bằng 0 và ScoreHidden = true trong vài giờ đầu sau khi đăng, như ở trang bài.
public sealed record CreatorTopicDto(
    Guid Id,
    string Title,
    string Type,
    DateTimeOffset PublishedAtUtc,
    int PeriodViewCount,
    int ViewCount,
    int AnswerCount,
    int UpvoteCount,
    int BookmarkCount,
    bool ScoreHidden);
