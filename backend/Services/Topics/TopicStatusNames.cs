using TechForum.Api.Enums;

namespace TechForum.Api.Services;

public static class TopicStatusNames
{
    // "published", "pending" (chờ duyệt video) hoặc "draft".
    public static string ToApi(TopicStatus status) => status switch
    {
        TopicStatus.Published => "published",
        TopicStatus.AwaitingReview => "pending",
        _ => "draft"
    };
}
