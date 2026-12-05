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

    // Ngược lại của ToApi; null khi không lọc theo trạng thái.
    public static TopicStatus? FromApi(string? status) => status switch
    {
        "published" => TopicStatus.Published,
        "pending" => TopicStatus.AwaitingReview,
        "draft" => TopicStatus.Draft,
        _ => null
    };
}
