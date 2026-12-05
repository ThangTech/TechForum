using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;
using TechForum.Api.Tests.Fakes;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class AnswerImageServiceTests
{
    private const string Author = "member-a";

    [Fact]
    public async Task FindAsync_WithoutImages_ReturnsNothing()
    {
        var result = await CreateService(new InMemoryMediaAssetRepository())
            .FindAsync(Author, "<p>Chỉ có chữ</p>", null, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task FindAsync_ReturnsTheApprovedImagesOfTheAuthor()
    {
        var image = CreateImage(1);
        var service = CreateService(new InMemoryMediaAssetRepository(image));

        var result = await service.FindAsync(Author, Body(image, image), null, CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Same(image, Assert.Single(result.Value!));
    }

    public static TheoryData<string> UnusableImages => ["someone-else", "in-a-topic", "in-another-answer", "pending", "video"];

    [Theory]
    [MemberData(nameof(UnusableImages))]
    public async Task FindAsync_RefusesImagesThatCannotBeUsed(string kind)
    {
        var image = CreateImage(1);
        switch (kind)
        {
            case "someone-else": image.UploaderId = "member-b"; break;
            case "in-a-topic": image.TopicId = TestIds.Id(30); break;
            case "in-another-answer": image.AnswerId = TestIds.Id(31); break;
            case "pending": image.ReviewStatus = MediaReviewStatus.Pending; break;
            case "video": image.ContentType = "video/mp4"; break;
        }
        var service = CreateService(new InMemoryMediaAssetRepository(image));

        var result = await service.FindAsync(Author, Body(image), TestIds.Id(20), CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal("bodyHtml", result.Field);
    }

    [Fact]
    public async Task FindAsync_WhileEditing_KeepsTheImagesOfThisAnswer()
    {
        var image = CreateImage(1);
        image.AnswerId = TestIds.Id(20);
        var service = CreateService(new InMemoryMediaAssetRepository(image));

        var result = await service.FindAsync(Author, Body(image), TestIds.Id(20), CancellationToken.None);

        Assert.True(result.Succeeded);
        Assert.Single(result.Value!);
    }

    [Fact]
    public async Task FindAsync_RefusesMoreImagesThanTheLimit()
    {
        var images = Enumerable.Range(1, AnswerImageService.MaxImagesPerAnswer + 1).Select(CreateImage).ToArray();
        var service = CreateService(new InMemoryMediaAssetRepository(images));

        var result = await service.FindAsync(Author, Body(images), null, CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Contains($"tối đa {AnswerImageService.MaxImagesPerAnswer} ảnh", result.Message);
    }

    [Fact]
    public async Task FindAsync_UsesTheLimitForNewMembers()
    {
        var image = CreateImage(1);
        var limits = new FakeContentLimitService { MediaPerAnswerRefusal = "Tài khoản mới được chèn tối đa 5 ảnh." };
        var service = new AnswerImageService(new InMemoryMediaAssetRepository(image), limits, TestMediaRules.Create());

        var result = await service.FindAsync(Author, Body(image), null, CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error);
        Assert.Equal("Tài khoản mới được chèn tối đa 5 ảnh.", result.Message);
    }

    [Fact]
    public async Task AttachAsync_WhileEditing_DetachesTheImagesThatWereRemoved()
    {
        var kept = CreateImage(1);
        var removed = CreateImage(2);
        var added = CreateImage(3);
        kept.AnswerId = TestIds.Id(20);
        removed.AnswerId = TestIds.Id(20);
        var service = CreateService(new InMemoryMediaAssetRepository(kept, removed, added));
        var answer = new Answer { Id = TestIds.Id(20), AuthorId = Author, BodyHtml = Body(kept, added) };

        await service.AttachAsync(answer, [kept, added], isNew: false, CancellationToken.None);

        Assert.Equal(TestIds.Id(20), kept.AnswerId);
        Assert.Equal(TestIds.Id(20), added.AnswerId);
        Assert.Null(removed.AnswerId);
    }

    private static AnswerImageService CreateService(InMemoryMediaAssetRepository repository) =>
        new(repository, new FakeContentLimitService(), TestMediaRules.Create());

    private static string Body(params MediaAsset[] images) =>
        "<p>Kết quả:</p>" + string.Concat(images.Select(image => $"<p><img src=\"{image.PublicUrl}\" alt=\"\"></p>"));

    internal static MediaAsset CreateImage(int number)
    {
        var id = TestIds.Id(100 + number);
        return new MediaAsset
        {
            Id = id,
            UploaderId = Author,
            RelativePath = $"techforum/images/{id:N}",
            PublicUrl = $"https://res.cloudinary.com/{TestMediaRules.CloudName}/image/upload/v1/techforum/images/{id:N}.png",
            ContentType = "image/png",
            ReviewStatus = MediaReviewStatus.Approved,
        };
    }
}
