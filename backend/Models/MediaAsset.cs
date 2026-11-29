using TechForum.Api.Enums;

namespace TechForum.Api.Models;

public sealed class MediaAsset
{
    public Guid Id { get; set; }
    public required string UploaderId { get; set; }
    public ApplicationUser Uploader { get; set; } = null!;
    public required string RelativePath { get; set; }
    public required string PublicUrl { get; set; }
    public required string ContentType { get; set; }
    public long Length { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public Guid? TopicId { get; set; }
    public Topic? Topic { get; set; }

    // Video mới chờ duyệt: người khác chỉ thấy khung "đang được kiểm duyệt" cho tới khi được duyệt.
    public MediaReviewStatus ReviewStatus { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    // Quản trị viên đã duyệt; null khi máy quét duyệt hoặc tệp không cần duyệt.
    public string? ReviewedById { get; set; }
}
