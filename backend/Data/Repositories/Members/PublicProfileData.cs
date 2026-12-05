using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed record PublicProfileData(
    ApplicationUser User,
    int PublishedTopicCount,
    int PublicAnswerCount,
    int ReceivedUpvoteCount,
    int FollowerCount,
    int FollowingCount,
    bool IsFollowedByViewer,
    IReadOnlyList<ProfileSkillData> Skills,
    IReadOnlyList<Topic> RecentTopics,
    int ArticleCount = 0,
    int QuestionCount = 0,
    long TotalViewCount = 0);

// Một câu trả lời công khai trên trang cá nhân, kèm tiêu đề bài để biết nó trả lời cho bài nào.
public sealed record MemberAnswerData(
    Guid Id,
    Guid TopicId,
    string TopicTitle,
    string BodyHtml,
    DateTimeOffset CreatedAtUtc,
    int Score,
    bool IsAccepted,
    bool IsReply);

// IsChosen: thành viên tự chọn; nếu không thì kỹ năng được suy ra từ thẻ trong nội dung công khai của họ.
public sealed record ProfileSkillData(Guid TagId, string Name, string Slug, int TopicCount, bool IsChosen = false);
