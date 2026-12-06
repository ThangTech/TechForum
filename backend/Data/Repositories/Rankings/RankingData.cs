using TechForum.Api.Enums;

namespace TechForum.Api.Data.Repositories;

// Hoạt động của một bài công khai trong khoảng thời gian xếp hạng.
// Upvotes là 0 khi điểm của bài còn bị ẩn; Bookmarks, Answers chỉ tính của người khác (không tính tác giả).
public sealed record TopicActivityData(
    Guid TopicId,
    string AuthorId,
    DateTimeOffset PublishedAtUtc,
    int Views,
    int Upvotes,
    int Bookmarks,
    int Answers);

public sealed record RankedTopicData(
    Guid Id,
    string Title,
    TopicType Type,
    Guid CategoryId,
    string CategoryName,
    string CategorySlug,
    string AuthorId,
    string AuthorName);

public sealed record RankedAuthorData(
    string Id,
    string DisplayName,
    string? AvatarUrl,
    string? Bio,
    int Reputation,
    int FollowerCount);
