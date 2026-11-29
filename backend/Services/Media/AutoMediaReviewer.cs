using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Enums;

namespace TechForum.Api.Services;

public enum AutoReviewStep
{
    // Đã xong phần của máy (tự duyệt, tự gỡ, hoặc để lại ghi chú cho quản trị viên), hoặc video không còn chờ.
    Done,
    // Thử lại sau: bản nhẹ chưa tạo xong hoặc Gemini tạm lỗi, và còn lượt thử.
    RetryLater
}

// Quét một video chờ duyệt bằng Gemini trên bản nhẹ của Cloudinary: chắc chắn an toàn thì duyệt (bài chờ duyệt lên
// luôn), chắc chắn vi phạm thì gỡ (bài về bản nháp), còn lại để quản trị viên quyết kèm kết luận của máy.
public sealed class AutoMediaReviewer
{
    public const string DownloadClient = "media-review-download";

    private readonly IAdminMediaRepository repository;
    private readonly IAdminMediaService reviewService;
    private readonly IMediaModerator moderator;
    private readonly ICloudMediaClient cloud;
    private readonly MediaUrlRules rules;
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IOptions<GeminiOptions> options;
    private readonly ILogger<AutoMediaReviewer> logger;

    public AutoMediaReviewer(
        IAdminMediaRepository repository,
        IAdminMediaService reviewService,
        IMediaModerator moderator,
        ICloudMediaClient cloud,
        MediaUrlRules rules,
        IHttpClientFactory httpClientFactory,
        IOptions<GeminiOptions> options,
        ILogger<AutoMediaReviewer> logger)
    {
        this.repository = repository;
        this.reviewService = reviewService;
        this.moderator = moderator;
        this.cloud = cloud;
        this.rules = rules;
        this.httpClientFactory = httpClientFactory;
        this.options = options;
        this.logger = logger;
    }

    public async Task<AutoReviewStep> ReviewAsync(Guid mediaId, CancellationToken cancellationToken)
    {
        if (!moderator.IsConfigured) return AutoReviewStep.Done;

        var media = await repository.GetPendingAsync(mediaId, cancellationToken);
        // Bản nháp chưa ai thấy: quét khi tác giả bấm đăng.
        if (media?.Topic is null || media.Topic.Status == TopicStatus.Draft || media.AutoReviewNote is not null ||
            !media.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
        {
            return AutoReviewStep.Done;
        }

        var settings = options.Value;
        media.AutoReviewAttempts++;
        var verdict = await CheckAsync(media.PublicUrl, settings, cancellationToken);
        if (verdict.Kind == MediaVerdictKind.Unavailable && media.AutoReviewAttempts < settings.VideoMaxAttempts)
        {
            await repository.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Chưa quét được video {MediaId} (lần {Attempt}): {Reason}. Sẽ thử lại.",
                mediaId, media.AutoReviewAttempts, verdict.Reason);
            return AutoReviewStep.RetryLater;
        }

        logger.LogInformation("Máy quét video {MediaId}: {Verdict}", mediaId, verdict.Describe());
        if (verdict.ApprovesVideo)
        {
            media.AutoReviewNote = verdict.Describe();
            await repository.SaveChangesAsync(cancellationToken);
            await reviewService.ApproveAsync(mediaId, administratorId: null, cancellationToken);
        }
        else if (verdict.RemovesVideo)
        {
            await repository.SaveChangesAsync(cancellationToken);
            var reason = $"hệ thống kiểm duyệt tự động phát hiện nội dung không phù hợp ({verdict.Reason.Trim().TrimEnd('.')})";
            await reviewService.RejectAsync(mediaId, administratorId: null, reason.Length <= 300 ? reason : reason[..300], cancellationToken);
        }
        else
        {
            // Không chắc, hoặc đã thử hết số lần: ghi chú lại và để quản trị viên quyết.
            media.AutoReviewNote = verdict.Describe();
            await repository.SaveChangesAsync(cancellationToken);
        }
        return AutoReviewStep.Done;
    }

    private async Task<MediaVerdict> CheckAsync(string videoUrl, GeminiOptions settings, CancellationToken cancellationToken)
    {
        var asset = rules.TryGetCloudAsset(videoUrl);
        if (asset is null) return MediaVerdict.Unavailable("Video không nằm trên Cloudinary nên không có bản nhẹ để quét.");

        try
        {
            using var client = httpClientFactory.CreateClient(DownloadClient);
            using var response = await client.GetAsync(cloud.CreateReviewCopyUrl(asset), HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            // Cloudinary trả 423 (hoặc 404) khi bản nhẹ còn đang được tạo.
            if (!response.IsSuccessStatusCode)
            {
                return MediaVerdict.Unavailable($"Bản nhẹ của video chưa sẵn sàng ({(int)response.StatusCode}).");
            }
            if (response.Content.Headers.ContentLength > settings.MaxInlineBytes)
            {
                return new MediaVerdict(MediaVerdictKind.Uncertain, 0, [], "Video quá lớn để quét tự động.");
            }

            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            return await moderator.CheckAsync(bytes, "video/mp4", isVideo: true, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Không tải được bản nhẹ của video để quét.");
            return MediaVerdict.Unavailable("Không tải được bản nhẹ của video.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return MediaVerdict.Unavailable("Tải bản nhẹ của video quá lâu.");
        }
    }
}
