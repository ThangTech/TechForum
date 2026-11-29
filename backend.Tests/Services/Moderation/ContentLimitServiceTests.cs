using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class ContentLimitServiceTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-29T12:00:00Z");
    private readonly FakeRepository repository = new();

    [Fact]
    public async Task CheckUploadAsync_NewMemberWithThreeVideos_IsRefusedUntilTheOldestLeavesTheWindow()
    {
        repository.Standing = new MemberStanding(Now.AddDays(-1), 0);
        repository.Videos = new WindowCount(3, Now.AddHours(-20));

        var refusal = await CreateService().CheckUploadAsync("member", isVideo: true, default);

        Assert.NotNull(refusal);
        Assert.Contains("Tài khoản mới", refusal.Message);
        Assert.Contains("3 video", refusal.Message);
        // Video cũ nhất được tải 20 giờ trước, nên 4 giờ nữa có lại lượt.
        Assert.Equal(4 * 3600, refusal.RetryAfterSeconds);
    }

    [Theory]
    [InlineData(-8, 0)] // đủ 7 ngày
    [InlineData(-1, 10)] // đủ 10 điểm danh tiếng
    public async Task CheckUploadAsync_MemberThatIsNoLongerNew_GetsTheWiderLimit(int createdDaysAgo, int reputation)
    {
        repository.Standing = new MemberStanding(Now.AddDays(createdDaysAgo), reputation);
        repository.Videos = new WindowCount(3, Now.AddHours(-1));
        repository.Uploads = new WindowCount(20, Now.AddHours(-1));

        Assert.Null(await CreateService().CheckUploadAsync("member", isVideo: true, default));
    }

    [Fact]
    public async Task CheckUploadAsync_CountsImagesAndVideosTogether()
    {
        repository.Standing = new MemberStanding(Now.AddDays(-30), 200);
        repository.Uploads = new WindowCount(100, Now.AddHours(-2));

        var refusal = await CreateService().CheckUploadAsync("member", isVideo: false, default);

        Assert.NotNull(refusal);
        Assert.Contains("100 ảnh và video", refusal.Message);
        Assert.DoesNotContain("Tài khoản mới", refusal.Message);
    }

    [Fact]
    public async Task CheckPublishAsync_LimitsOnlyNewMembers()
    {
        repository.Topics = new WindowCount(5, Now.AddHours(-3));

        repository.Standing = new MemberStanding(Now.AddDays(-2), 0);
        Assert.NotNull(await CreateService().CheckPublishAsync("member", default));

        repository.Standing = new MemberStanding(Now.AddDays(-30), 0);
        Assert.Null(await CreateService().CheckPublishAsync("member", default));
    }

    [Theory]
    [InlineData(5, 0, false)] // vừa đủ giới hạn
    [InlineData(6, 0, true)]
    [InlineData(6, 50, false)] // không còn là tài khoản mới
    public async Task CheckMediaPerTopicAsync_AllowsFiveMediaForNewMembers(int mediaCount, int reputation, bool refused)
    {
        repository.Standing = new MemberStanding(Now.AddDays(-1), reputation);

        var message = await CreateService().CheckMediaPerTopicAsync("member", mediaCount, default);

        Assert.Equal(refused, message is not null);
    }

    private ContentLimitService CreateService() =>
        new(repository, Options.Create(new ContentLimitOptions()), new FixedTimeProvider());

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class FakeRepository : IContentLimitRepository
    {
        public MemberStanding? Standing { get; set; }
        public WindowCount Uploads { get; set; } = new(0, null);
        public WindowCount Videos { get; set; } = new(0, null);
        public WindowCount Topics { get; set; } = new(0, null);

        public Task<MemberStanding?> GetStandingAsync(string userId, CancellationToken cancellationToken) =>
            Task.FromResult(Standing);

        public Task<WindowCount> CountUploadsSinceAsync(string userId, DateTimeOffset since, bool videosOnly, CancellationToken cancellationToken) =>
            Task.FromResult(videosOnly ? Videos : Uploads);

        public Task<WindowCount> CountPublishedTopicsSinceAsync(string userId, DateTimeOffset since, CancellationToken cancellationToken) =>
            Task.FromResult(Topics);
    }
}
