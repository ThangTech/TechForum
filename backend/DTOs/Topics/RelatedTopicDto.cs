namespace TechForum.Api.Dtos;

public sealed record RelatedTopicDto(
    Guid Id,
    string Title,
    string Summary,
    string Type,
    TopicCategoryDto Category,
    TopicAuthorDto Author,
    DateTimeOffset PublishedAtUtc,
    int SharedTagCount,
    bool IsSameCategory,
    int ViewCount,
    // Điểm bình chọn; 0 và ScoreHidden = true trong vài giờ đầu sau khi đăng, như ở danh sách bài.
    int Score,
    bool ScoreHidden);
