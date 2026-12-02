using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class AutoMediaReviewerTests
{
    private const string VideoUrl = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/0123456789abcdef0123456789abcdef.mp4";

    private readonly FakeRepository repository = new();
    private readonly FakeReviewService reviews = new();
    private readonly FakeMediaModerator moderator = new();
    private readonly FakeDownloads downloads = new();
    private readonly FakePublicCache cache = new();

    [Fact]
    public async Task ReviewAsync_ASafeVideo_IsApprovedByTheMachine()
    {
        var media = AddVideo();
        moderator.Verdict = new MediaVerdict(MediaVerdictKind.Safe, 0.95, [], "Quay màn hình lỗi build.");

        var step = await CreateReviewer().ReviewAsync(media.Id, default);

        Assert.Equal(AutoReviewStep.Done, step);
        Assert.Equal([media.Id], reviews.Approved);
        // Bài vừa lên: bộ nhớ đệm của khách phải bị xóa để bài hiện ngay.
        Assert.Equal(1, cache.Evictions);
        Assert.Equal((5, "video/mp4", true), Assert.Single(moderator.Calls));
        // Máy quét bản nhẹ, không phải bản đầy đủ.
        Assert.Contains("q_auto:low", Assert.Single(downloads.Urls));
    }

    [Fact]
    public async Task ReviewAsync_AClearlyUnsafeVideo_IsRemovedWithTheReason()
    {
        var media = AddVideo();
        moderator.Verdict = new MediaVerdict(MediaVerdictKind.Unsafe, 0.97, ["violence"], "Có cảnh bạo lực.");

        await CreateReviewer().ReviewAsync(media.Id, default);

        var (id, reason) = Assert.Single(reviews.Rejected);
        Assert.Equal(media.Id, id);
        Assert.Contains("Có cảnh bạo lực", reason);
    }

    [Fact]
    public async Task ReviewAsync_WhenTheMachineIsNotSure_LeavesANoteForTheAdministrator()
    {
        var media = AddVideo();
        moderator.Verdict = new MediaVerdict(MediaVerdictKind.Uncertain, 0.5, [], "Hình hơi mờ.");

        await CreateReviewer().ReviewAsync(media.Id, default);

        Assert.Empty(reviews.Approved);
        Assert.Empty(reviews.Rejected);
        Assert.Contains("không chắc", media.AutoReviewNote);
    }

    [Fact]
    public async Task ReviewAsync_WhenTheLightCopyIsNotReady_TriesAgainLater()
    {
        var media = AddVideo();
        downloads.Status = (HttpStatusCode)423;

        var step = await CreateReviewer().ReviewAsync(media.Id, default);

        Assert.Equal(AutoReviewStep.RetryLater, step);
        Assert.Equal(1, media.AutoReviewAttempts);
        Assert.Null(media.AutoReviewNote);
        Assert.Empty(moderator.Calls);
    }

    [Fact]
    public async Task ReviewAsync_AfterTheLastAttempt_LeavesTheVideoToTheAdministrator()
    {
        var media = AddVideo();
        media.AutoReviewAttempts = 3;
        moderator.Verdict = MediaVerdict.Unavailable("Dịch vụ kiểm duyệt đã hết lượt tạm thời.");

        var step = await CreateReviewer().ReviewAsync(media.Id, default);

        Assert.Equal(AutoReviewStep.Done, step);
        Assert.Contains("chưa quét được", media.AutoReviewNote);
    }

    [Fact]
    public async Task ReviewAsync_AnImageThatWaits_IsCheckedOnTheImageItself()
    {
        var media = AddVideo();
        media.ContentType = "image/png";
        media.PublicUrl = "https://res.cloudinary.com/demo-cloud/image/upload/v1/techforum/images/0123456789abcdef0123456789abcdef.png";

        await CreateReviewer().ReviewAsync(media.Id, default);

        Assert.Equal(media.PublicUrl, Assert.Single(downloads.Urls));
        Assert.Equal((5, "image/png", false), Assert.Single(moderator.Calls));
        Assert.Equal([media.Id], reviews.Approved);
    }

    [Fact]
    public async Task ReviewAsync_AVideoOfADraft_IsLeftUntilThePostIsPublished()
    {
        var media = AddVideo();
        media.Topic!.Status = TopicStatus.Draft;

        await CreateReviewer().ReviewAsync(media.Id, default);

        Assert.Empty(moderator.Calls);
        Assert.Equal(0, media.AutoReviewAttempts);
    }

    private MediaAsset AddVideo()
    {
        var topic = new Topic { Id = TestIds.Id(10), Title = "Lỗi build", Slug = "loi-build", Summary = "Tóm tắt", BodyHtml = "", AuthorId = "uploader", Status = TopicStatus.AwaitingReview };
        var media = new MediaAsset
        {
            Id = TestIds.Id(20), UploaderId = "uploader", RelativePath = "techforum/videos/x", PublicUrl = VideoUrl,
            ContentType = "video/mp4", TopicId = topic.Id, Topic = topic, ReviewStatus = MediaReviewStatus.Pending
        };
        repository.Item = media;
        return media;
    }

    private AutoMediaReviewer CreateReviewer() => new(
        repository, reviews, moderator, new FakeCloudMediaClient(), TestMediaRules.Create(), downloads,
        Options.Create(new GeminiOptions { ApiKey = "test", VideoMaxAttempts = 4 }), cache, NullLogger<AutoMediaReviewer>.Instance);

    private sealed class FakePublicCache : IPublicCache
    {
        public int Evictions { get; private set; }

        public Task EvictAsync(CancellationToken cancellationToken)
        {
            Evictions++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeDownloads : IHttpClientFactory
    {
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public List<string> Urls { get; } = [];

        public HttpClient CreateClient(string name) => new(new Handler(this));

        private sealed class Handler(FakeDownloads owner) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                owner.Urls.Add(request.RequestUri!.ToString());
                return Task.FromResult(new HttpResponseMessage(owner.Status) { Content = new ByteArrayContent([1, 2, 3, 4, 5]) });
            }
        }
    }

    private sealed class FakeReviewService : IAdminMediaService
    {
        public List<Guid> Approved { get; } = [];
        public List<(Guid Id, string Reason)> Rejected { get; } = [];

        public Task<Result> ApproveAsync(Guid mediaId, string? administratorId, CancellationToken cancellationToken)
        {
            Approved.Add(mediaId);
            return Task.FromResult(Result.Success());
        }

        public Task<Result> RejectAsync(Guid mediaId, string? administratorId, string reason, CancellationToken cancellationToken)
        {
            Rejected.Add((mediaId, reason));
            return Task.FromResult(Result.Success());
        }

        public Task<PagedResultDto<AdminMediaReviewDto>> GetPendingPageAsync(AdminMediaQuery query, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }

    private sealed class FakeRepository : IAdminMediaRepository
    {
        public MediaAsset? Item { get; set; }

        public Task<MediaAsset?> GetPendingAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Item?.Id == id ? Item : null);

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<AdminMediaPage> GetPendingPageAsync(int page, int pageSize, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<string>> GetOtherPendingUrlsAsync(Guid topicId, Guid mediaId, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<Guid>> GetUncheckedPendingIdsAsync(int maxAttempts, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}
