namespace TechForum.Api.Dtos;

public sealed record PublicProfileDto(
    string Id,
    string DisplayName,
    string? Bio,
    string? AvatarUrl,
    DateTimeOffset JoinedAtUtc,
    int PublishedTopicCount,
    int PublicAnswerCount,
    int ReceivedUpvoteCount,
    int FollowerCount,
    int FollowingCount,
    bool IsFollowedByViewer,
    IReadOnlyList<ProfileSkillDto> Skills,
    IReadOnlyList<ProfileBadgeDto> Badges,
    IReadOnlyList<TopicSummaryDto> RecentTopics,
    int Reputation = 0,
    int ArticleCount = 0,
    int QuestionCount = 0,
    // Tổng lượt đọc các bài công khai của thành viên.
    long TotalViewCount = 0);

// Câu trả lời công khai trên trang cá nhân. Excerpt là chữ thuần, cắt ngắn; câu trả lời chỉ có ảnh thì là "[Ảnh]".
public sealed record MemberAnswerDto(
    Guid Id,
    Guid TopicId,
    string TopicTitle,
    string Excerpt,
    DateTimeOffset CreatedAtUtc,
    int Score,
    bool ScoreHidden,
    bool IsAccepted,
    bool IsReply);

public sealed record ProfileSkillDto(Guid TagId, string Name, string Slug, int TopicCount, bool IsChosen);

public sealed record ProfileBadgeDto(string Code, string Name, string Description);

public sealed record FollowStatusDto(bool IsFollowing, int FollowerCount);
