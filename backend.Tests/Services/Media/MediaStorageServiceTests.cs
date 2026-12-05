using TechForum.Api.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class MediaStorageServiceTests : IDisposable
{
    private const string UserId = "member-a";
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0];
    private static readonly byte[] Mp4 = [0, 0, 0, 0x18, (byte)'f', (byte)'t', (byte)'y', (byte)'p', (byte)'m', (byte)'p', (byte)'4', (byte)'2'];

    private readonly string testRoot = Path.Combine(
        Path.GetTempPath(),
        $"techforum-media-tests-{Guid.NewGuid():N}");
    private readonly FakeMediaAssetRepository repository = new();
    private readonly FakeCloudMediaClient cloud = new();
    private readonly FakeContentLimitService limits = new();
    private readonly FakeImageUploadCheck imageCheck = new();

    // ---- tải lên

    [Fact]
    public async Task StoreImageAsync_WithValidPng_SendsItToCloudinaryUnderAGeneratedId()
    {
        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "../../unsafe.exe", "image/png"), ImageUsage.Topic, default);

        Assert.True(result.Succeeded);
        var upload = Assert.Single(cloud.Uploads);
        Assert.Matches("^techforum/images/[a-f0-9]{32}$", upload.PublicId);
        Assert.Equal(CloudResourceType.Image, upload.Type);
        // Tên tệp thành viên gửi lên không được dùng ở đâu cả.
        Assert.DoesNotContain("unsafe", upload.FileName);
        Assert.Matches("^https://res\\.cloudinary\\.com/demo-cloud/image/upload/v\\d+/techforum/images/[a-f0-9]{32}\\.png$", result.Value!.Link);
        Assert.Equal(result.Value.Link, result.Value.Path);
        Assert.False(Directory.Exists(testRoot), "nothing is written to the disk any more");
    }

    [Fact]
    public async Task StoreImageAsync_KeepsOnlyTheAddressAndTheIdInTheDatabase()
    {
        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        var asset = Assert.Single(repository.Items);
        Assert.Equal(result.Value!.Id, asset.Id);
        Assert.Equal(UserId, asset.UploaderId);
        Assert.Equal(result.Value.Link, asset.PublicUrl);
        Assert.Equal(cloud.Uploads[0].PublicId, asset.RelativePath);
        Assert.Equal("image/png", asset.ContentType);
        Assert.Equal(Png.Length, asset.Length);
    }

    [Fact]
    public async Task StoreVideoAsync_WithValidMp4_UsesTheVideoFolderAndKind()
    {
        var result = await CreateService().StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.True(result.Succeeded);
        var upload = Assert.Single(cloud.Uploads);
        Assert.Equal(CloudResourceType.Video, upload.Type);
        Assert.Matches("^techforum/videos/[a-f0-9]{32}$", upload.PublicId);
        Assert.Matches("/video/upload/v\\d+/techforum/videos/[a-f0-9]{32}\\.mp4$", result.Value!.Link);
    }

    [Theory]
    [InlineData(false, ErrorType.Validation)]
    [InlineData(true, ErrorType.Unavailable)]
    public async Task StoreImageAsync_RefusedByTheFallbackCheck_IsDeletedFromCloudinary(bool unavailable, ErrorType expected)
    {
        imageCheck.Result = new ImageCheckResult(ImageCheckOutcome.Refused, "Ảnh không phù hợp.", unavailable);

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.Equal(expected, result.Error);
        Assert.Equal("Ảnh không phù hợp.", result.Message);
        Assert.Single(cloud.Deleted);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreImageAsync_WhenTheMachineCannotCheckIt_KeepsTheImageWaitingForReview()
    {
        imageCheck.Result = ImageCheckResult.NeedsReview;

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.True(result.Succeeded);
        Assert.True(result.Value!.PendingReview);
        Assert.True(imageCheck.LastCanWaitForReview);
        Assert.Equal(TechForum.Api.Enums.MediaReviewStatus.Pending, Assert.Single(repository.Items).ReviewStatus);
        Assert.Empty(cloud.Deleted);
    }

    [Fact]
    public async Task StoreVideoAsync_DoesNotUseTheImageCheck()
    {
        await CreateService().StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.Equal(0, imageCheck.Calls);
    }

    [Fact]
    public async Task StoreAsync_ImagesAreShownAtOnceAndVideosWaitForReview()
    {
        var service = CreateService();

        await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);
        await service.StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.Equal(TechForum.Api.Enums.MediaReviewStatus.Approved, repository.Items[0].ReviewStatus);
        Assert.Equal(TechForum.Api.Enums.MediaReviewStatus.Pending, repository.Items[1].ReviewStatus);
    }

    [Fact]
    public async Task StoreVideoAsync_WhenTheDailyLimitIsUsed_RefusesWithTheWaitAndUploadsNothing()
    {
        limits.UploadRefusal = new LimitRefusal("Bạn đã tải đủ số video trong ngày", "Tài khoản mới được tối đa 3 video trong 24 giờ.", 3600);

        var result = await CreateService().StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.Equal(ErrorType.TooManyRequests, result.Error);
        Assert.Equal(3600, result.RetryAfterSeconds);
        Assert.Empty(cloud.Uploads);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreVideoAsync_LongerThanTwoMinutes_IsDeletedFromCloudinaryAndRefused()
    {
        cloud.VideoSeconds = 121;

        var result = await CreateService().StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Contains("2 phút", result.Message);
        Assert.Single(cloud.Deleted);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreVideoAsync_ExactlyTwoMinutes_IsKept()
    {
        cloud.VideoSeconds = 120;

        var result = await CreateService().StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.True(result.Succeeded);
        Assert.Empty(cloud.Deleted);
    }

    [Theory]
    [InlineData("image/png")]
    [InlineData("text/plain")]
    public async Task StoreImageAsync_WithSpoofedOrMismatchedContent_RejectsFileBeforeUploading(string contentType)
    {
        var file = CreateFile("<script>alert(1)</script>"u8.ToArray(), "fake.png", contentType);

        var result = await CreateService().StoreImageAsync(UserId, file, ImageUsage.Topic, default);

        Assert.False(result.Succeeded);
        Assert.False((result.Error == ErrorType.Unavailable));
        Assert.Empty(cloud.Uploads);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreImageAsync_WithAPictureThatIsTooBigOrEmpty_IsRejected()
    {
        var service = CreateService();

        var tooBig = await service.StoreImageAsync(UserId, CreateFile([.. Png, .. new byte[2000]], "a.png", "image/png"), ImageUsage.Topic, default);
        var empty = await service.StoreImageAsync(UserId, CreateFile([], "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.False(tooBig.Succeeded);
        Assert.False(empty.Succeeded);
        Assert.Empty(cloud.Uploads);
    }

    [Fact]
    public async Task StoreImageAsync_WhenCloudinaryIsNotConfigured_IsUnavailableAndSavesNothing()
    {
        cloud.IsConfigured = false;

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.True((result.Error == ErrorType.Unavailable));
        Assert.DoesNotContain("cloudinary", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreImageAsync_WhenCloudinaryFails_IsUnavailableAndSavesNothing()
    {
        cloud.Fails = true;

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.True((result.Error == ErrorType.Unavailable));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreImageAsync_WhenCloudinaryRefusesTheFile_TellsTheMemberWhyAndIsNotAnOutage()
    {
        cloud.RejectWith = "File size too large. Got 10847345. Maximum is 10485760.";

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.False(result.Succeeded);
        // Tệp bị từ chối là lỗi 400 để thành viên sửa, không phải 503 để thử lại sau.
        Assert.False((result.Error == ErrorType.Unavailable));
        Assert.Contains("vượt quá kích thước", result.Message);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreVideoAsync_WhenCloudinaryRefusesTheFile_TellsTheMemberWhy()
    {
        cloud.RejectWith = "Failed to ping video";

        var result = await CreateService().StoreVideoAsync(UserId, CreateFile(Mp4, "clip.mp4", "video/mp4"), default);

        Assert.False((result.Error == ErrorType.Unavailable));
        Assert.Contains("Không đọc được tệp", result.Message);
    }

    [Fact]
    public async Task StoreImageAsync_WhenCloudinaryGivesAnUnknownAddress_DeletesTheFileAndRefuses()
    {
        cloud.AddressToReturn = "https://res.cloudinary.com/other-cloud/image/upload/v1/x/y.png";

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        Assert.True((result.Error == ErrorType.Unavailable));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task StoreImageAsync_WhenTheRecordCannotBeSaved_DeletesTheUploadedFile()
    {
        repository.FailToAdd = true;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default));

        var deleted = Assert.Single(cloud.Deleted);
        Assert.Equal(cloud.Uploads[0].PublicId, deleted.PublicId);
    }

    // ---- xóa tệp chưa dùng

    [Fact]
    public async Task DeleteUnusedAsync_WithOwnedOrphan_RemovesTheFileFromCloudinaryAndTheRecord()
    {
        var service = CreateService();
        var upload = await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        var result = await service.DeleteUnusedAsync(UserId, upload.Value!.Id, default);

        Assert.True(result.Succeeded);
        Assert.Empty(repository.Items);
        Assert.Equal(new CloudAsset(CloudResourceType.Image, cloud.Uploads[0].PublicId), Assert.Single(cloud.Deleted));
    }

    [Fact]
    public async Task DeleteUnusedAsync_WithADifferentOwner_DoesNotRevealOrDeleteMedia()
    {
        var service = CreateService();
        var upload = await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        var result = await service.DeleteUnusedAsync("member-b", upload.Value!.Id, default);

        Assert.Equal(ErrorType.NotFound, result.Error);
        Assert.Single(repository.Items);
        Assert.Empty(cloud.Deleted);
    }

    [Fact]
    public async Task StoreImageAsync_ForAnAnswer_RefusesWhenTheMachineCannotCheckIt()
    {
        // Câu trả lời hiện ngay cho mọi người, nên ảnh không được chờ duyệt: máy quét lỗi thì báo thử lại sau.
        imageCheck.Result = new ImageCheckResult(ImageCheckOutcome.Refused, "Chưa kiểm tra được ảnh lúc này.", IsUnavailable: true);

        var result = await CreateService().StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Answer, default);

        Assert.Equal(ErrorType.Unavailable, result.Error);
        Assert.False(imageCheck.LastCanWaitForReview);
        Assert.Empty(repository.Items);
        Assert.Single(cloud.Deleted);
    }

    [Fact]
    public async Task DeleteUnusedAsync_WithAnImageOfAnAnswer_RejectsDeletion()
    {
        var service = CreateService();
        var upload = await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Answer, default);
        repository.Items[0].AnswerId = TestIds.Id(20);

        var result = await service.DeleteUnusedAsync(UserId, upload.Value!.Id, default);

        Assert.Equal(ErrorType.Conflict, result.Error);
        Assert.Single(repository.Items);
        Assert.Empty(cloud.Deleted);
    }

    [Fact]
    public async Task DeleteUnusedAsync_WithAttachedMedia_RejectsDeletion()
    {
        var service = CreateService();
        var upload = await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);
        repository.Items[0].TopicId = TestIds.Id(10);

        var result = await service.DeleteUnusedAsync(UserId, upload.Value!.Id, default);

        Assert.Equal(ErrorType.Conflict, result.Error);
        Assert.Single(repository.Items);
        Assert.Empty(cloud.Deleted);
    }

    [Fact]
    public async Task DeleteUnusedAsync_WhenCloudinaryFails_KeepsTheRecordSoItCanBeTriedAgain()
    {
        var service = CreateService();
        var upload = await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);
        cloud.Fails = true;

        var result = await service.DeleteUnusedAsync(UserId, upload.Value!.Id, default);

        Assert.Equal(ErrorType.Unavailable, result.Error);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task DeleteUnusedAsync_WithAFileOfTheTimeBeforeCloudinary_DeletesItFromTheDisk()
    {
        var folder = Path.Combine(testRoot, "uploads", "images");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}.png";
        var path = Path.Combine(folder, name);
        await File.WriteAllBytesAsync(path, Png);
        var legacy = new MediaAsset
        {
            Id = Guid.NewGuid(), UploaderId = UserId, RelativePath = Path.Combine("images", name),
            PublicUrl = $"/media/images/{name}", ContentType = "image/png", Length = Png.Length, CreatedAtUtc = DateTimeOffset.UtcNow
        };
        repository.Items.Add(legacy);

        var result = await CreateService().DeleteUnusedAsync(UserId, legacy.Id, default);

        Assert.True(result.Succeeded);
        Assert.False(File.Exists(path));
        Assert.Empty(cloud.Deleted);
    }

    // ---- dọn tệp không ai dùng

    [Fact]
    public async Task CleanupOrphansAsync_DeletesOldOrphansOfBothKindsAndKeepsTheRestOfTheBatchWhenOneFails()
    {
        var service = CreateService();
        var first = await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);
        var second = await service.StoreVideoAsync(UserId, CreateFile(Mp4, "b.mp4", "video/mp4"), default);
        var third = await service.StoreImageAsync(UserId, CreateFile(Png, "c.png", "image/png"), ImageUsage.Topic, default);
        foreach (var item in repository.Items)
        {
            item.CreatedAtUtc = DateTimeOffset.UtcNow.AddHours(-48);
        }

        // Tệp thứ hai chưa xóa được lúc này.
        cloud.UndeletableIds.Add(cloud.Uploads[1].PublicId);

        var count = await service.CleanupOrphansAsync(default);

        Assert.Equal(2, count);
        Assert.Equal([second.Value!.Id], repository.Items.Select(item => item.Id));
        Assert.Contains(cloud.Deleted, item => item.PublicId == cloud.Uploads[0].PublicId);
        Assert.Contains(cloud.Deleted, item => item.PublicId == cloud.Uploads[2].PublicId);
        Assert.NotEqual(first.Value!.Id, third.Value!.Id);
    }

    [Fact]
    public async Task CleanupOrphansAsync_LeavesFilesThatAreNotOldEnough()
    {
        var service = CreateService();
        await service.StoreImageAsync(UserId, CreateFile(Png, "a.png", "image/png"), ImageUsage.Topic, default);

        var count = await service.CleanupOrphansAsync(default);

        Assert.Equal(0, count);
        Assert.Single(repository.Items);
        Assert.Empty(cloud.Deleted);
    }

    public void Dispose()
    {
        if (!Directory.Exists(testRoot)) return;
        var resolved = Path.GetFullPath(testRoot);
        var tempRoot = Path.GetFullPath(Path.GetTempPath());
        if (!resolved.StartsWith(tempRoot, StringComparison.OrdinalIgnoreCase) ||
            !Path.GetFileName(resolved).StartsWith("techforum-media-tests-", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Test media path không an toàn để dọn.");
        }

        Directory.Delete(resolved, true);
    }

    private MediaStorageService CreateService()
    {
        var environment = new FakeEnvironment { ContentRootPath = testRoot };
        var options = Options.Create(new MediaOptions
        {
            StoragePath = "uploads",
            RequestPath = "/media",
            MaxImageBytes = 1024,
            MaxVideoBytes = 2048,
            MaxVideoSeconds = 120
        });
        return new MediaStorageService(
            environment, options, repository, cloud, limits, imageCheck, TestMediaRules.Create(), TimeProvider.System,
            NullLogger<MediaStorageService>.Instance);
    }

    private static FormFile CreateFile(byte[] bytes, string name, string contentType)
    {
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "file", name)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }

    private sealed class FakeEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "TechForum.Api.Tests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Test";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private sealed class FakeMediaAssetRepository : IMediaAssetRepository
    {

        public Task<IReadOnlyList<string>> GetPendingMediaUrlsAsync(Guid topicId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<string>>([]);
        public List<MediaAsset> Items { get; } = [];

        // Giả lập DB từ chối bản ghi.
        public bool FailToAdd { get; set; }

        public Task AddAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
        {
            if (FailToAdd)
            {
                throw new InvalidOperationException("Không lưu được vào cơ sở dữ liệu.");
            }

            Items.Add(mediaAsset);
            return Task.CompletedTask;
        }

        public Task<MediaAsset?> GetOwnedAsync(
            Guid id,
            string uploaderId,
            CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(item =>
                item.Id == id && item.UploaderId == uploaderId));

        public Task<IReadOnlyList<MediaAsset>> GetOwnedUnattachedByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            string uploaderId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>(Items.Where(item =>
                ids.Contains(item.Id) &&
                item.UploaderId == uploaderId &&
                item.TopicId == null).ToList());

        public Task<IReadOnlyList<MediaAsset>> GetOwnedAvailableForTopicByIdsAsync(
            IReadOnlyCollection<Guid> ids,
            string uploaderId,
            Guid topicId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>(Items.Where(item =>
                ids.Contains(item.Id) &&
                item.UploaderId == uploaderId &&
                (item.TopicId == null || item.TopicId == topicId)).ToList());

        public Task<IReadOnlyList<MediaAsset>> GetOwnedImagesForAnswerAsync(
            IReadOnlyCollection<string> urls, string uploaderId, Guid? answerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>([]);

        public Task<IReadOnlyList<MediaAsset>> GetAttachedToAnswerAsync(Guid answerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>([]);

        public Task<IReadOnlyList<MediaAsset>> GetOrphansOlderThanAsync(
            DateTimeOffset threshold,
            int take,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<MediaAsset>>(Items
                .Where(item => item.TopicId == null && item.AnswerId == null && item.CreatedAtUtc < threshold)
                .Take(take)
                .ToList());

        public Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
        {
            Items.Remove(mediaAsset);
            return Task.CompletedTask;
        }
    }
}
