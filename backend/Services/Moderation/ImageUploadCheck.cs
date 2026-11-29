namespace TechForum.Api.Services;

// Ảnh đã được add-on của Cloudinary quét thì thôi. Add-on chưa bật hoặc hết lượt (khoảng 50 ảnh mỗi tháng ở gói miễn
// phí) thì hỏi Gemini. Gemini cũng không trả lời được (hết lượt, lỗi) thì ảnh trong bài chờ quản trị viên duyệt, còn
// avatar bị từ chối; không ảnh nào hiện cho mọi người mà chưa được kiểm tra. Chưa cấu hình Gemini thì chỉ có Cloudinary.
public sealed class ImageUploadCheck : IImageUploadCheck
{
    private readonly IMediaModerator moderator;
    private readonly ILogger<ImageUploadCheck> logger;

    public ImageUploadCheck(IMediaModerator moderator, ILogger<ImageUploadCheck> logger)
    {
        this.moderator = moderator;
        this.logger = logger;
    }

    public async Task<ImageCheckResult> CheckAsync(CloudUpload upload, IFormFile file, string contentType, bool canWaitForReview,
        CancellationToken cancellationToken)
    {
        if (upload.Moderated || !moderator.IsConfigured) return ImageCheckResult.Accepted;

        byte[] bytes;
        await using (var input = file.OpenReadStream())
        using (var buffer = new MemoryStream())
        {
            await input.CopyToAsync(buffer, cancellationToken);
            bytes = buffer.ToArray();
        }

        var verdict = await moderator.CheckAsync(bytes, contentType, isVideo: false, cancellationToken);
        if (verdict.AllowsImage) return ImageCheckResult.Accepted;
        if (verdict.Kind == MediaVerdictKind.Unavailable && canWaitForReview)
        {
            logger.LogInformation("Chưa quét được ảnh ({Reason}); ảnh chờ duyệt.", verdict.Reason);
            return ImageCheckResult.NeedsReview;
        }

        logger.LogInformation("Ảnh bị từ chối khi quét dự phòng: {Verdict}", verdict.Describe());
        return verdict.Kind == MediaVerdictKind.Unavailable
            ? new ImageCheckResult(ImageCheckOutcome.Refused, "Chưa kiểm tra được ảnh lúc này. Vui lòng thử lại sau ít phút.", IsUnavailable: true)
            : new ImageCheckResult(ImageCheckOutcome.Refused,
                "Ảnh có thể chứa nội dung không phù hợp (khỏa thân, bạo lực, ma túy...) nên không được tải lên. " +
                "Nếu đây là ảnh chụp màn hình bình thường, hãy thử cắt bớt phần không liên quan rồi tải lại.",
                IsUnavailable: false);
    }
}
