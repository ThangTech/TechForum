using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class ImageUploadCheckTests
{
    private readonly FakeMediaModerator moderator = new();

    [Fact]
    public async Task CheckAsync_AnImageCloudinaryAlreadyChecked_IsNotSentToGemini()
    {
        var result = await CreateCheck().CheckAsync(new CloudUpload("u", Moderated: true), CreateFile(), "image/png", true, default);

        Assert.Equal(ImageCheckOutcome.Accepted, result.Outcome);
        Assert.Empty(moderator.Calls);
    }

    [Fact]
    public async Task CheckAsync_WhenCloudinaryDidNotCheck_AsksGeminiWithTheImage()
    {
        var result = await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", true, default);

        Assert.Equal(ImageCheckOutcome.Accepted, result.Outcome);
        Assert.Equal((4, "image/png", false), Assert.Single(moderator.Calls));
    }

    [Theory]
    [InlineData(MediaVerdictKind.Unsafe, true)]
    [InlineData(MediaVerdictKind.Uncertain, true)]
    [InlineData(MediaVerdictKind.Unsafe, false)]
    public async Task CheckAsync_RefusesAnImageThatIsNotClearlySafe(MediaVerdictKind kind, bool canWait)
    {
        moderator.Verdict = new MediaVerdict(kind, 0.9, [], "");

        var result = await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", canWait, default);

        Assert.Equal(ImageCheckOutcome.Refused, result.Outcome);
        Assert.False(result.IsUnavailable);
    }

    [Theory]
    [InlineData(true, ImageCheckOutcome.NeedsReview)]
    [InlineData(false, ImageCheckOutcome.Refused)] // avatar không chờ duyệt được
    public async Task CheckAsync_WhenGeminiIsOutOfQuota_SendsPostImagesToTheReviewQueue(bool canWait, ImageCheckOutcome expected)
    {
        moderator.Verdict = MediaVerdict.Unavailable("Dịch vụ kiểm duyệt đã hết lượt tạm thời.");

        var result = await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", canWait, default);

        Assert.Equal(expected, result.Outcome);
    }

    [Fact]
    public async Task CheckAsync_WithoutAGeminiKey_KeepsTheOldBehaviour()
    {
        moderator.IsConfigured = false;

        Assert.Equal(ImageCheckOutcome.Accepted, (await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", true, default)).Outcome);
        Assert.Empty(moderator.Calls);
    }

    private ImageUploadCheck CreateCheck() => new(moderator, NullLogger<ImageUploadCheck>.Instance);

    private static FormFile CreateFile() =>
        new(new MemoryStream([1, 2, 3, 4]), 0, 4, "file", "a.png") { Headers = new HeaderDictionary(), ContentType = "image/png" };
}
