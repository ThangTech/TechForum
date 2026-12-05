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
    // Ảnh chèn trong câu trả lời. Một tệp chỉ thuộc một nơi: hoặc bài (TopicId) hoặc câu trả lời (AnswerId).
    public Guid? AnswerId { get; set; }
    public Answer? Answer { get; set; }

    // Video mới chờ duyệt: người khác chỉ thấy khung "đang được kiểm duyệt" cho tới khi được duyệt.
    public MediaReviewStatus ReviewStatus { get; set; }
    public DateTimeOffset? ReviewedAtUtc { get; set; }
    // Quản trị viên đã duyệt; null khi máy quét duyệt hoặc tệp không cần duyệt.
    public string? ReviewedById { get; set; }

    // Số lần máy (Gemini) đã thử quét video, và kết luận của nó cho quản trị viên đọc trong hàng chờ.
    // Có ghi chú nghĩa là máy đã xong phần mình (không chắc, hoặc thử hết số lần), video chờ người duyệt.
    public int AutoReviewAttempts { get; set; }
    public string? AutoReviewNote { get; set; }
}
