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

// Quét một tệp chờ duyệt bằng Gemini: video thì trên bản nhẹ của Cloudinary, ảnh (lúc tải lên máy chưa quét được) thì
// trên chính ảnh. Chắc chắn an toàn thì duyệt (bài chờ duyệt lên luôn), chắc chắn vi phạm thì gỡ (bài về bản nháp),
// còn lại để quản trị viên quyết kèm kết luận của máy.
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
    private readonly IPublicCache publicCache;
    private readonly ILogger<AutoMediaReviewer> logger;

    public AutoMediaReviewer(
        IAdminMediaRepository repository,
        IAdminMediaService reviewService,
        IMediaModerator moderator,
        ICloudMediaClient cloud,
        MediaUrlRules rules,
        IHttpClientFactory httpClientFactory,
        IOptions<GeminiOptions> options,
        IPublicCache publicCache,
        ILogger<AutoMediaReviewer> logger)
    {
        this.repository = repository;
        this.reviewService = reviewService;
        this.moderator = moderator;
        this.cloud = cloud;
        this.rules = rules;
        this.httpClientFactory = httpClientFactory;
        this.options = options;
        this.publicCache = publicCache;
        this.logger = logger;
    }

    public async Task<AutoReviewStep> ReviewAsync(Guid mediaId, CancellationToken cancellationToken)
    {
        if (!moderator.IsConfigured) return AutoReviewStep.Done;

        var media = await repository.GetPendingAsync(mediaId, cancellationToken);
        // Bản nháp chưa ai thấy: quét khi tác giả bấm đăng.
        if (media?.Topic is null || media.Topic.Status == TopicStatus.Draft || media.AutoReviewNote is not null)
        {
            return AutoReviewStep.Done;
        }

        var settings = options.Value;
        media.AutoReviewAttempts++;
        var isVideo = media.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);
        var verdict = await CheckAsync(media.PublicUrl, media.ContentType, isVideo, settings, cancellationToken);
        if (verdict.Kind == MediaVerdictKind.Unavailable && media.AutoReviewAttempts < settings.VideoMaxAttempts)
        {
            await repository.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Chưa quét được tệp {MediaId} (lần {Attempt}): {Reason}. Sẽ thử lại.",
                mediaId, media.AutoReviewAttempts, verdict.Reason);
            return AutoReviewStep.RetryLater;
        }

        logger.LogInformation("Máy quét {Kind} {MediaId}: {Verdict}", isVideo ? "video" : "ảnh", mediaId, verdict.Describe());
        if (verdict.Approves)
        {
            media.AutoReviewNote = verdict.Describe();
            await repository.SaveChangesAsync(cancellationToken);
            await reviewService.ApproveAsync(mediaId, administratorId: null, cancellationToken);
            await publicCache.EvictAsync(cancellationToken);
        }
        else if (verdict.Removes)
        {
            await repository.SaveChangesAsync(cancellationToken);
            var reason = $"hệ thống kiểm duyệt tự động phát hiện nội dung không phù hợp ({verdict.Reason.Trim().TrimEnd('.')})";
            await reviewService.RejectAsync(mediaId, administratorId: null, reason.Length <= 300 ? reason : reason[..300], cancellationToken);
            await publicCache.EvictAsync(cancellationToken);
        }
        else
        {
            // Không chắc, hoặc đã thử hết số lần: ghi chú lại và để quản trị viên quyết.
            media.AutoReviewNote = verdict.Describe();
            await repository.SaveChangesAsync(cancellationToken);
        }
        return AutoReviewStep.Done;
    }

    private async Task<MediaVerdict> CheckAsync(
        string mediaUrl, string contentType, bool isVideo, GeminiOptions settings, CancellationToken cancellationToken)
    {
        var asset = rules.TryGetCloudAsset(mediaUrl);
        if (asset is null) return MediaVerdict.Unavailable("Tệp không nằm trên Cloudinary nên không tải về để quét được.");

        try
        {
            using var client = httpClientFactory.CreateClient(DownloadClient);
            var downloadUrl = isVideo ? cloud.CreateReviewCopyUrl(asset) : mediaUrl;
            using var response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            // Cloudinary trả 423 (hoặc 404) khi bản nhẹ của video còn đang được tạo.
            if (!response.IsSuccessStatusCode)
            {
                return MediaVerdict.Unavailable($"Tệp để quét chưa sẵn sàng ({(int)response.StatusCode}).");
            }
            if (response.Content.Headers.ContentLength > settings.MaxInlineBytes)
            {
                return new MediaVerdict(MediaVerdictKind.Uncertain, 0, [], "Tệp quá lớn để quét tự động.");
            }

            var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
            return await moderator.CheckAsync(bytes, isVideo ? "video/mp4" : contentType, isVideo, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Không tải được tệp để quét.");
            return MediaVerdict.Unavailable("Không tải được tệp để quét.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return MediaVerdict.Unavailable("Tải tệp để quét quá lâu.");
        }
    }
}
