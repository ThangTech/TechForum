namespace TechForum.Api.Services;

public interface IImageUploadCheck
{
    // canWaitForReview: ảnh trong bài có thể chờ quản trị viên (bài chờ duyệt như video) khi máy không quét được;
    // avatar thì không, vì nó hiện ngay ở mọi nơi.
    Task<ImageCheckResult> CheckAsync(CloudUpload upload, IFormFile file, string contentType, bool canWaitForReview,
        CancellationToken cancellationToken);
}

public enum ImageCheckOutcome
{
    Accepted,
    // Máy không quét được (hết lượt, lỗi): nhận ảnh nhưng ảnh chờ duyệt.
    NeedsReview,
    // Ảnh bị từ chối và phải xóa khỏi Cloudinary.
    Refused
}

// IsUnavailable: từ chối vì không kiểm tra được lúc này (503, thử lại sau); false là ảnh không phù hợp (400).
public sealed record ImageCheckResult(ImageCheckOutcome Outcome, string? Message = null, bool IsUnavailable = false)
{
    public static readonly ImageCheckResult Accepted = new(ImageCheckOutcome.Accepted);
    public static readonly ImageCheckResult NeedsReview = new(ImageCheckOutcome.NeedsReview);
}
