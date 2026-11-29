using TechForum.Api.Services;
using Xunit;

namespace TechForum.Api.Tests.Services;

public sealed class PendingVideoHtmlTests
{
    private const string Pending = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/a.mp4";
    private const string Approved = "https://res.cloudinary.com/demo-cloud/video/upload/v1/techforum/videos/b.mp4";

    private const string Body =
        "<p>Trước</p><video controls=\"\" preload=\"metadata\" src=\"" + Pending + "\"></video>" +
        "<p>Giữa</p><video controls=\"\" src=\"" + Approved + "\"></video><p>Sau</p>";

    [Fact]
    public void Hide_ReplacesOnlyThePendingVideoWithTheNotice()
    {
        var html = PendingVideoHtml.Hide(Body, [Pending]);

        Assert.DoesNotContain(Pending, html);
        Assert.Contains(Approved, html);
        Assert.Contains("đang được kiểm duyệt", html);
        Assert.StartsWith("<p>Trước</p><p class=\"media-pending\">", html);
        Assert.EndsWith("<p>Sau</p>", html);
    }

    [Fact]
    public void Remove_TakesTheVideoOutAndKeepsTheRest()
    {
        var html = PendingVideoHtml.Remove(Body, Pending);

        Assert.Equal("<p>Trước</p><p>Giữa</p><video controls=\"\" src=\"" + Approved + "\"></video><p>Sau</p>", html);
    }

    [Fact]
    public void Hide_WithAnAddressThatLooksLikeAPattern_MatchesItLiterally()
    {
        // Dấu chấm trong địa chỉ không được hiểu là "ký tự bất kỳ".
        var html = PendingVideoHtml.Hide(Body, [Pending.Replace(".mp4", "xmp4")]);

        Assert.Equal(Body, html);
    }
}
