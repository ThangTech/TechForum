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

    public async Task<Result> ApproveAsync(Guid mediaId, string administratorId, CancellationToken cancellationToken)
    {
        var media = await repository.GetPendingAsync(mediaId, cancellationToken);
        if (media?.Topic is null) return Result.Fail(ErrorType.NotFound, NotFoundTitle, NotFoundMessage);

        media.ReviewStatus = MediaReviewStatus.Approved;
        media.ReviewedAtUtc = timeProvider.GetUtcNow();
        media.ReviewedById = administratorId;
        await repository.SaveChangesAsync(cancellationToken);

        await auditService.RecordAsync(administratorId, "media.approve", "media", media.Id.ToString(),
            "pending", "approved", "Video phù hợp", cancellationToken);
        await notificationService.AddMediaReviewedAsync(media.UploaderId, media.Topic.Id, media.Topic.Title, approved: true, null, cancellationToken);
        return Result.Success();
    }

    // Gỡ video khỏi nội dung bài rồi xóa tệp. Xóa trên Cloudinary lỗi thì tệp chỉ bị tách khỏi bài, và việc dọn tệp
    // mồ côi hằng ngày sẽ xóa sau; video đã không còn trong bài nên không ai xem được nữa.
    public async Task<Result> RejectAsync(Guid mediaId, string administratorId, string reason, CancellationToken cancellationToken)
    {
        var media = await repository.GetPendingAsync(mediaId, cancellationToken);
        if (media?.Topic is null) return Result.Fail(ErrorType.NotFound, NotFoundTitle, NotFoundMessage);

        var topic = media.Topic;
        topic.BodyHtml = PendingVideoHtml.Remove(topic.BodyHtml, media.PublicUrl);
        topic.UpdatedAtUtc = timeProvider.GetUtcNow();
        media.TopicId = null;
        media.Topic = null;
        await repository.SaveChangesAsync(cancellationToken);

        if (await TryDeleteFileAsync(media, cancellationToken))
        {
            await repository.DeleteAsync(media, cancellationToken);
        }

        var trimmedReason = reason.Trim();
        await auditService.RecordAsync(administratorId, "media.reject", "media", mediaId.ToString(),
            "pending", $"gỡ khỏi bài {topic.Id}", trimmedReason, cancellationToken);
        await notificationService.AddMediaReviewedAsync(media.UploaderId, topic.Id, topic.Title, approved: false, trimmedReason, cancellationToken);
        return Result.Success();
    }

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
            new TopicAuthorDto(media.Uploader.Id, media.Uploader.DisplayName),
            new AdminMediaTopicDto(media.Topic!.Id, media.Topic.Title));
    }
}
