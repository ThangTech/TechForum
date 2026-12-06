using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

public class RankingQuery
{
    // Hôm nay (24 giờ), tuần (7 ngày), tháng (30 ngày) hoặc mọi lúc; bỏ trống là tuần.
    [RegularExpression("(?i)^(day|week|month|all)$", ErrorMessage = "Khoảng thời gian chỉ hỗ trợ 'day', 'week', 'month' hoặc 'all'.")]
    public string? Period { get; init; }

    [Range(1, 50, ErrorMessage = "Số mục phải từ 1 đến 50.")]
    public int Limit { get; init; } = 20;
}

public sealed class TopicRankingQuery : RankingQuery, IValidatableObject
{
    public Guid? CategoryId { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CategoryId == Guid.Empty)
        {
            yield return new ValidationResult("Mã chuyên mục không hợp lệ.", ["categoryId"]);
        }
    }
}

// ViewCount, AnswerCount là số trong khoảng thời gian đã chọn, không phải tổng của bài.
public sealed record RankedTopicDto(
    int Rank,
    Guid Id,
    string Title,
    string Type,
    TopicCategoryDto Category,
    TopicAuthorDto Author,
    int Heat,
    int ViewCount,
    int AnswerCount);

public sealed record RankedAuthorDto(
    int Rank,
    string Id,
    string DisplayName,
    string? AvatarUrl,
    string? Bio,
    int Heat,
    int Reputation,
    int FollowerCount);

// GeneratedAtUtc: lúc tính bảng (kết quả được lưu đệm vài phút).
public sealed record RankingDto<T>(string Period, DateTimeOffset GeneratedAtUtc, IReadOnlyList<T> Items);
