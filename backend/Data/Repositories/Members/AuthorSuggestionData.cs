namespace TechForum.Api.Data.Repositories;

// Sở thích của người xem, đếm thô; service quy ra điểm.
// ReadTagCounts, LikedTagCounts: số bài công khai có thẻ đó mà người xem đã đọc / đã lưu hoặc bình chọn tốt.
// ReadCountsByAuthor: số bài của mỗi tác giả khác mà người xem đã đọc.
public sealed record ViewerInterestData(
    IReadOnlyList<Guid> SkillTagIds,
    IReadOnlyDictionary<Guid, int> ReadTagCounts,
    IReadOnlyDictionary<Guid, int> LikedTagCounts,
    IReadOnlyDictionary<string, int> ReadCountsByAuthor);

// Số bài công khai của một tác giả có một thẻ.
public sealed record AuthorTagData(string AuthorId, Guid TagId, string TagName, int TopicCount);

public sealed record SuggestedAuthorData(
    string Id,
    string DisplayName,
    string? AvatarUrl,
    string? Bio,
    int Reputation,
    int FollowerCount);
