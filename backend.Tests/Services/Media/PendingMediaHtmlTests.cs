using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class PendingMediaHtmlTests
{
    private const string Pending = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/a.mp4";
    private const string Approved = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/b.mp4";

    private const string Body =
        "<p>Trước</p><video controls=\"\" preload=\"metadata\" src=\"" + Pending + "\"></video>" +
        "<p>Giữa</p><video controls=\"\" src=\"" + Approved + "\"></video><p>Sau</p>";

    [Fact]
    public void Hide_LeavesOutOnlyThePendingVideo()
    {
        var html = PendingMediaHtml.Hide(Body, [Pending]);

        Assert.Equal("<p>Trước</p><p>Giữa</p><video controls=\"\" src=\"" + Approved + "\"></video><p>Sau</p>", html);
    }

    [Fact]
    public void Remove_TakesTheVideoOutAndKeepsTheRest()
    {
        var html = PendingMediaHtml.Remove(Body, Pending);

        Assert.Equal("<p>Trước</p><p>Giữa</p><video controls=\"\" src=\"" + Approved + "\"></video><p>Sau</p>", html);
    }

    [Fact]
    public void Hide_AlsoLeavesOutAPendingImage()
    {
        const string image = "https://res.cloudinary.com/demo-cloud/image/upload/v1/techforum/images/c.png";
        var html = PendingMediaHtml.Hide("<p>A</p><img alt=\"\" src=\"" + image + "\"><p>B</p>", [image]);

        Assert.Equal("<p>A</p><p>B</p>", html);
    }

    [Fact]
    public void Hide_WithAnAddressThatLooksLikeAPattern_MatchesItLiterally()
    {
        // Dấu chấm trong địa chỉ không được hiểu là "ký tự bất kỳ".
        var html = PendingMediaHtml.Hide(Body, [Pending.Replace(".mp4", "xmp4")]);

        Assert.Equal(Body, html);
    }
}
