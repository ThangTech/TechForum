namespace TechForum.Api.Dtos;

public sealed record TopicCategoryDto(Guid Id, string Name, string Slug);
public sealed record TopicAuthorDto(string Id, string DisplayName);
public sealed record TopicTagDto(Guid Id, string Name, string Slug);
public sealed record TopicDiscussionDto(
    int AnswerCount,
    bool HasAcceptedAnswer,
    DateTimeOffset? LastActivityAtUtc,
    int BookmarkCount);

public sealed record TopicSummaryDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string Type,
    TopicCategoryDto Category,
    TopicAuthorDto Author,
    IReadOnlyList<TopicTagDto> Tags,
    DateTimeOffset PublishedAtUtc,
    bool IsPinned,
    bool IsDiscussionLocked,
    int ViewCount,
    int ShareCount,
    TopicDiscussionDto? Discussion = null,
    string? CoverImageUrl = null,
    // Bằng 0 khi điểm của bài mới còn bị ẩn.
    int Score = 0,
    bool ScoreHidden = false);

public sealed record TopicDetailDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string BodyHtml,
    string Type,
    TopicCategoryDto Category,
    TopicAuthorDto Author,
    IReadOnlyList<TopicTagDto> Tags,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset PublishedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    bool IsPinned,
    bool IsDiscussionLocked,
    int ViewCount,
    int ShareCount,
    // Bằng 0 khi điểm của bài mới còn bị ẩn.
    int Score = 0,
    bool ScoreHidden = false,
    // Số ảnh, video còn chờ duyệt. Người đọc khác không thấy chúng trong BodyHtml; tác giả thì vẫn thấy.
    int PendingMediaCount = 0,
    // Bài chờ duyệt ảnh, video, chỉ tác giả mở được.
    bool IsAwaitingReview = false);

public sealed record TopicEngagementDto(int ViewCount, int ShareCount);
