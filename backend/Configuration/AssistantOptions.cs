namespace TechForum.Api.Configuration;

// Trợ lý AI trong trang đọc bài. Dùng khóa và model của mục Gemini.
public sealed class AssistantOptions
{
    public const string SectionName = "Assistant";

    public int PerMinute { get; init; } = 3;
    public int PerDay { get; init; } = 30;

    // Gói miễn phí cho 500 lượt mỗi ngày; chừa khoảng 100 lượt cho việc duyệt ảnh và video.
    public int SitePerDay { get; init; } = 400;

    public int MaxOutputTokens { get; init; } = 1_000;
    public int TimeoutSeconds { get; init; } = 30;
}
