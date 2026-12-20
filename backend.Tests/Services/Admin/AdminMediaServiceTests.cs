using Microsoft.Extensions.Logging.Abstractions;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class AdminMediaServiceTests
{
    private const string VideoUrl = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/0123456789abcdef0123456789abcdef.mp4";

    private readonly FakeRepository repository = new();
    private readonly FakeCloudMediaClient cloud = new();
    private readonly FakeAudit audit = new();
    private readonly FakeNotifications notifications = new();

    [Fact]
    public async Task ApproveAsync_ShowsTheVideoRecordsItAndTellsTheUploader()
    {
        var media = AddPendingVideo();

        var result = await CreateService().ApproveAsync(media.Id, "admin", default);

        Assert.True(result.Succeeded);
        Assert.Equal(MediaReviewStatus.Approved, media.ReviewStatus);
        Assert.Equal("admin", media.ReviewedById);
        Assert.NotNull(media.ReviewedAtUtc);
        Assert.Equal(["media.approve"], audit.Actions);
        Assert.Equal(("uploader", MediaReviewOutcome.VideoShown), Assert.Single(notifications.Reviews));
        Assert.Equal(TopicStatus.Published, media.Topic!.Status);
    }

    [Fact]
    public async Task ApproveAsync_TheLastVideoOfAWaitingPost_PublishesThePostNow()
    {
        var media = AddPendingVideo(TopicStatus.AwaitingReview);
        var topic = media.Topic!;

        await CreateService().ApproveAsync(media.Id, "admin", default);

        Assert.Equal(TopicStatus.Published, topic.Status);
        Assert.NotNull(topic.PublishedAtUtc);
        Assert.Equal(("uploader", MediaReviewOutcome.TopicPublished), Assert.Single(notifications.Reviews));
    }

    [Fact]
    public async Task ApproveAsync_WhenThePostHasAnotherVideoWaiting_KeepsItWaitingAndDoesNotNotifyYet()
    {
        var media = AddPendingVideo(TopicStatus.AwaitingReview);
        repository.OtherPending = true;

        await CreateService().ApproveAsync(media.Id, "admin", default);

        Assert.Equal(TopicStatus.AwaitingReview, media.Topic!.Status);
        Assert.Null(media.Topic.PublishedAtUtc);
        Assert.Empty(notifications.Reviews);
    }

    [Fact]
    public async Task RejectAsync_ForAWaitingPost_SendsThePostBackToDraft()
    {
        var media = AddPendingVideo(TopicStatus.AwaitingReview);
        var topic = media.Topic!;

        await CreateService().RejectAsync(media.Id, "admin", "Không phù hợp", default);

        Assert.Equal(TopicStatus.Draft, topic.Status);
        Assert.Null(topic.PublishedAtUtc);
        Assert.Equal(("uploader", MediaReviewOutcome.TopicBackToDraft), Assert.Single(notifications.Reviews));
    }

    [Fact]
    public async Task RejectAsync_RemovesTheVideoFromThePostAndDeletesTheFile()
    {
        var media = AddPendingVideo();
        var topic = media.Topic!;

        var result = await CreateService().RejectAsync(media.Id, "admin", "  Có hình ảnh bạo lực  ", default);

        Assert.True(result.Succeeded);
        Assert.Equal("<p>Mô tả lỗi</p><p>Cảm ơn</p>", topic.BodyHtml);
        Assert.Null(media.TopicId);
        Assert.Single(cloud.Deleted);
        Assert.Same(media, repository.Deleted);
        Assert.Equal(["media.reject"], audit.Actions);
        Assert.Equal("Có hình ảnh bạo lực", audit.Reasons.Single());
        Assert.Equal(("uploader", MediaReviewOutcome.VideoRemoved), Assert.Single(notifications.Reviews));
        Assert.Equal(TopicStatus.Published, topic.Status);
    }

    [Fact]
    public async Task RejectAsync_WhenCloudinaryFails_KeepsTheDetachedFileForTheDailyCleanup()
    {
        var media = AddPendingVideo();
        cloud.Fails = true;

        var result = await CreateService().RejectAsync(media.Id, "admin", "Không phù hợp", default);

        Assert.True(result.Succeeded);
        Assert.Null(media.TopicId);
        Assert.DoesNotContain(VideoUrl, media.Topic?.BodyHtml ?? repository.Topic!.BodyHtml);
        Assert.Null(repository.Deleted);
    }

    [Fact]
    public async Task ApproveAsync_AnImageOfAWaitingPost_PublishesItAndMakesItTheCover()
    {
        const string imageUrl = "https://res.cloudinary.com/demo-cloud/image/upload/v1/techforum/images/0123456789abcdef0123456789abcdef.png";
        var media = AddPendingVideo(TopicStatus.AwaitingReview);
        media.ContentType = "image/png";
        media.PublicUrl = imageUrl;
        media.Topic!.BodyHtml = $"<p>Ảnh lỗi</p><img alt=\"\" src=\"{imageUrl}\">";

        await CreateService().ApproveAsync(media.Id, "admin", default);

        Assert.Equal(TopicStatus.Published, media.Topic.Status);
        Assert.Equal(imageUrl, media.Topic.CoverImageUrl);
        Assert.Equal([false], notifications.Kinds);
    }

    [Fact]
    public async Task ApproveAsync_ByTheMachine_DoesNotWriteTheAdminAuditLog()
    {
        var media = AddPendingVideo(TopicStatus.AwaitingReview);

        var result = await CreateService().ApproveAsync(media.Id, administratorId: null, default);

        Assert.True(result.Succeeded);
        Assert.Null(media.ReviewedById);
        Assert.Empty(audit.Actions);
        Assert.Equal(("uploader", MediaReviewOutcome.TopicPublished), Assert.Single(notifications.Reviews));
    }

    [Fact]
    public async Task ApproveAsync_ForAVideoThatIsNoLongerWaiting_ReturnsNotFound()
    {
        var result = await CreateService().ApproveAsync(Guid.NewGuid(), "admin", default);

        Assert.Equal(ErrorType.NotFound, result.Error);
        Assert.Empty(audit.Actions);
    }

    private MediaAsset AddPendingVideo(TopicStatus status = TopicStatus.Published)
    {
        var topic = new Topic
        {
            Id = TestIds.Id(10),
            Title = "Lỗi khi build Docker",
            Slug = "loi-khi-build-docker",
            Summary = "Tóm tắt",
            BodyHtml = $"<p>Mô tả lỗi</p><video controls=\"\" src=\"{VideoUrl}\"></video><p>Cảm ơn</p>",
            AuthorId = "uploader",
            Status = status,
            PublishedAtUtc = status == TopicStatus.Published ? DateTimeOffset.UtcNow.AddDays(-1) : null
        };
        var media = new MediaAsset
        {
            Id = TestIds.Id(20),
            UploaderId = "uploader",
            RelativePath = "techforum/videos/0123456789abcdef0123456789abcdef",
            PublicUrl = VideoUrl,
            ContentType = "video/mp4",
            TopicId = topic.Id,
            Topic = topic,
            ReviewStatus = MediaReviewStatus.Pending
        };
        repository.Item = media;
        repository.Topic = topic;
        return media;
    }

    private AdminMediaService CreateService() => new(
        repository, cloud, TestMediaRules.Create(), audit, notifications, TimeProvider.System, NullLogger<AdminMediaService>.Instance);

    private sealed class FakeRepository : IAdminMediaRepository
    {
        public MediaAsset? Item { get; set; }
        public Topic? Topic { get; set; }
        public MediaAsset? Deleted { get; private set; }

        public Task<AdminMediaPage> GetPendingPageAsync(int page, int pageSize, CancellationToken cancellationToken) =>
            Task.FromResult(new AdminMediaPage(Item is null ? [] : [Item], Item is null ? 0 : 1));

        public Task<MediaAsset?> GetPendingAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Item?.Id == id && Item.ReviewStatus == MediaReviewStatus.Pending ? Item : null);

        public bool OtherPending { get; set; }

        public Task<IReadOnlyList<string>> GetOtherPendingUrlsAsync(Guid topicId, Guid mediaId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>(OtherPending ? ["https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/other.mp4"] : []);

        public Task<IReadOnlyList<Guid>> GetUncheckedPendingIdsAsync(int maxAttempts, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Guid>>(Item is null ? [] : [Item.Id]);

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
        {
            Deleted = mediaAsset;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeAudit : IAdminAuditService
    {
        public List<string> Actions { get; } = [];
        public List<string> Reasons { get; } = [];

        public Task RecordAsync(string administratorId, string action, string targetType, string targetId,
            string? previousValue, string? newValue, string reason, CancellationToken cancellationToken)
        {
            Actions.Add(action);
            Reasons.Add(reason);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeNotifications : INotificationService
    {
        public List<(string Recipient, MediaReviewOutcome Outcome)> Reviews { get; } = [];

        public List<bool> Kinds { get; } = [];

        public Task AddMediaReviewedAsync(string recipientId, Guid topicId, string topicTitle, MediaReviewOutcome outcome, bool isVideo, string? reason, CancellationToken cancellationToken)
        {
            Reviews.Add((recipientId, outcome));
            Kinds.Add(isVideo);
            return Task.CompletedTask;
        }

        public Task<NotificationPageDto> GetPageAsync(string userId, bool unreadOnly, int page, int pageSize, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task AddAcceptedAnswerAsync(string recipientId, Guid topicId, Guid answerId, string topicTitle, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task AddNewAnswerAsync(string recipientId, Guid topicId, Guid answerId, string answerAuthorId, string answerAuthorName, string topicTitle, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task AddMentionAsync(string recipientId, Guid topicId, Guid answerId, string authorName, string topicTitle, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task AddNewFollowerAsync(string recipientId, string followerId, string followerName, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task AddUpvoteAsync(string recipientId, string voterId, string voterName, Guid topicId, Guid? answerId, string topicTitle, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task MarkAllReadAsync(string userId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<bool> MarkReadAsync(Guid id, string userId, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}
