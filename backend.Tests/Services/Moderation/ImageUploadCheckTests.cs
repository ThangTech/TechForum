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
        var refusal = await CreateCheck().CheckAsync(new CloudUpload("u", Moderated: true), CreateFile(), "image/png", default);

        Assert.Null(refusal);
        Assert.Empty(moderator.Calls);
    }

    [Fact]
    public async Task CheckAsync_WhenCloudinaryDidNotCheck_AsksGeminiWithTheImage()
    {
        var refusal = await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", default);

        Assert.Null(refusal);
        Assert.Equal((4, "image/png", false), Assert.Single(moderator.Calls));
    }

    [Theory]
    [InlineData(MediaVerdictKind.Unsafe, false)]
    [InlineData(MediaVerdictKind.Uncertain, false)]
    [InlineData(MediaVerdictKind.Unavailable, true)]
    public async Task CheckAsync_RefusesAnImageThatIsNotClearlySafe(MediaVerdictKind kind, bool unavailable)
    {
        moderator.Verdict = new MediaVerdict(kind, 0.9, [], "");

        var refusal = await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", default);

        Assert.NotNull(refusal);
        Assert.Equal(unavailable, refusal.IsUnavailable);
    }

    [Fact]
    public async Task CheckAsync_WithoutAGeminiKey_KeepsTheOldBehaviour()
    {
        moderator.IsConfigured = false;

        Assert.Null(await CreateCheck().CheckAsync(new CloudUpload("u"), CreateFile(), "image/png", default));
        Assert.Empty(moderator.Calls);
    }

    private ImageUploadCheck CreateCheck() => new(moderator, NullLogger<ImageUploadCheck>.Instance);

    private static FormFile CreateFile() =>
        new(new MemoryStream([1, 2, 3, 4]), 0, 4, "file", "a.png") { Headers = new HeaderDictionary(), ContentType = "image/png" };
}
