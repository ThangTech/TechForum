using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

// Hàng chờ "Duyệt media": quản trị viên xem video mới rồi cho hiện hoặc gỡ khỏi bài. Mỗi lần đều ghi nhật ký
// và báo cho người đăng.
public sealed class AdminMediaService : IAdminMediaService
{
    private const string NotFoundTitle = "Không tìm thấy video chờ duyệt";
    private const string NotFoundMessage = "Video không còn trong hàng chờ: có thể đã được duyệt, bị gỡ hoặc bài đã bị xóa.";

    private readonly IAdminMediaRepository repository;
    private readonly ICloudMediaClient cloud;
    private readonly MediaUrlRules rules;
    private readonly IAdminAuditService auditService;
    private readonly INotificationService notificationService;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<AdminMediaService> logger;

    public AdminMediaService(
        IAdminMediaRepository repository,
        ICloudMediaClient cloud,
        MediaUrlRules rules,
        IAdminAuditService auditService,
        INotificationService notificationService,
        TimeProvider timeProvider,
        ILogger<AdminMediaService> logger)
    {
        this.repository = repository;
        this.cloud = cloud;
        this.rules = rules;
        this.auditService = auditService;
        this.notificationService = notificationService;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    public async Task<PagedResultDto<AdminMediaReviewDto>> GetPendingPageAsync(AdminMediaQuery query, CancellationToken cancellationToken)
    {
        var page = await repository.GetPendingPageAsync(query.Page, query.PageSize, cancellationToken);
        var totalPages = page.TotalItems == 0 ? 0 : (int)Math.Ceiling(page.TotalItems / (double)query.PageSize);
        return new PagedResultDto<AdminMediaReviewDto>(
            page.Items.Select(Map).ToList(), query.Page, query.PageSize, page.TotalItems, totalPages);
    }

    public async Task<Result> ApproveAsync(Guid mediaId, string? administratorId, CancellationToken cancellationToken)
    {
        var media = await repository.GetPendingAsync(mediaId, cancellationToken);
        if (media?.Topic is null) return Result.Fail(ErrorType.NotFound, NotFoundTitle, NotFoundMessage);

        var now = timeProvider.GetUtcNow();
        var topic = media.Topic;
        media.ReviewStatus = MediaReviewStatus.Approved;
        media.ReviewedAtUtc = now;
        media.ReviewedById = administratorId;
        var otherPending = await repository.GetOtherPendingUrlsAsync(topic.Id, media.Id, cancellationToken);
        topic.CoverImageUrl = rules.FindFirstImageUrl(PendingMediaHtml.Hide(topic.BodyHtml, otherPending));
        // Tệp cuối cùng của bài chờ duyệt: bài lên, ngày đăng là lúc này để bài nằm đúng chỗ trong "Mới nhất".
        var outcome = MediaReviewOutcome.VideoShown;
        if (topic.Status == TopicStatus.AwaitingReview && otherPending.Count == 0)
        {
            topic.Status = TopicStatus.Published;
            topic.PublishedAtUtc = now;
            outcome = MediaReviewOutcome.TopicPublished;
        }
        await repository.SaveChangesAsync(cancellationToken);

        if (administratorId is not null)
        {
            await auditService.RecordAsync(administratorId, "media.approve", "media", media.Id.ToString(),
                "pending", outcome == MediaReviewOutcome.TopicPublished ? $"approved, đăng bài {topic.Id}" : "approved",
                IsVideo(media) ? "Video phù hợp" : "Ảnh phù hợp", cancellationToken);
        }
        // Bài vẫn còn video khác chờ duyệt thì chưa báo: tác giả nhận một thông báo khi cả bài lên.
        if (topic.Status != TopicStatus.AwaitingReview)
        {
            await notificationService.AddMediaReviewedAsync(media.UploaderId, topic.Id, topic.Title, outcome, IsVideo(media), null, cancellationToken);
        }
        return Result.Success();
    }

    // Gỡ video khỏi nội dung bài rồi xóa tệp. Xóa trên Cloudinary lỗi thì tệp chỉ bị tách khỏi bài, và việc dọn tệp
    // mồ côi hằng ngày sẽ xóa sau; video đã không còn trong bài nên không ai xem được nữa.
    public async Task<Result> RejectAsync(Guid mediaId, string? administratorId, string reason, CancellationToken cancellationToken)
    {
        var media = await repository.GetPendingAsync(mediaId, cancellationToken);
        if (media?.Topic is null) return Result.Fail(ErrorType.NotFound, NotFoundTitle, NotFoundMessage);

        var topic = media.Topic;
        topic.BodyHtml = PendingMediaHtml.Remove(topic.BodyHtml, media.PublicUrl);
        topic.UpdatedAtUtc = timeProvider.GetUtcNow();
        var stillPending = await repository.GetOtherPendingUrlsAsync(topic.Id, media.Id, cancellationToken);
        topic.CoverImageUrl = rules.FindFirstImageUrl(PendingMediaHtml.Hide(topic.BodyHtml, stillPending));
        // Bài chưa lên thì về bản nháp: tác giả quyết định đăng phần còn lại hay sửa lại. Bài đã đăng giữ nguyên.
        var outcome = MediaReviewOutcome.VideoRemoved;
        if (topic.Status == TopicStatus.AwaitingReview)
        {
            topic.Status = TopicStatus.Draft;
            topic.PublishedAtUtc = null;
            outcome = MediaReviewOutcome.TopicBackToDraft;
        }
        media.TopicId = null;
        media.Topic = null;
        await repository.SaveChangesAsync(cancellationToken);

        if (await TryDeleteFileAsync(media, cancellationToken))
        {
            await repository.DeleteAsync(media, cancellationToken);
        }

        var trimmedReason = reason.Trim();
        if (administratorId is not null)
        {
            await auditService.RecordAsync(administratorId, "media.reject", "media", mediaId.ToString(),
                "pending", outcome == MediaReviewOutcome.TopicBackToDraft ? $"gỡ khỏi bài {topic.Id}, bài về bản nháp" : $"gỡ khỏi bài {topic.Id}",
                trimmedReason, cancellationToken);
        }
        await notificationService.AddMediaReviewedAsync(media.UploaderId, topic.Id, topic.Title, outcome, IsVideo(media), trimmedReason, cancellationToken);
        return Result.Success();
    }

    private static bool IsVideo(MediaAsset media) => media.ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);

    private async Task<bool> TryDeleteFileAsync(MediaAsset media, CancellationToken cancellationToken)
    {
        var cloudAsset = rules.TryGetCloudAsset(media.PublicUrl);
        if (cloudAsset is null) return false;

        try
        {
            await cloud.DeleteAsync(cloudAsset, cancellationToken);
            return true;
        }
        catch (CloudMediaException exception)
        {
            logger.LogWarning(exception, "Không xóa được video bị gỡ {MediaId} trên Cloudinary; việc dọn tệp sẽ thử lại.", media.Id);
            return false;
        }
    }

    private static AdminMediaReviewDto Map(MediaAsset media)
    {
        return new AdminMediaReviewDto(
            media.Id,
            media.PublicUrl,
            media.ContentType,
            media.Length,
            media.CreatedAtUtc,
            media.AutoReviewNote,
            new TopicAuthorDto(media.Uploader.Id, media.Uploader.DisplayName),
            new AdminMediaTopicDto(media.Topic!.Id, media.Topic.Title, media.Topic.Status == TopicStatus.AwaitingReview));
    }
}
