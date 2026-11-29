using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// Đổi thẻ <video> trong nội dung đã làm sạch: video chờ duyệt thành khung báo cho người đọc, video bị gỡ thì bỏ hẳn.
// Nội dung đi qua HtmlSanitizer trước khi lưu nên thẻ luôn có dạng <video ... src="địa chỉ" ...></video>.
public static class PendingVideoHtml
{
    public const string Placeholder =
        "<p class=\"media-pending\">Video đang được kiểm duyệt và sẽ hiện khi được duyệt.</p>";

    public static string Hide(string html, IReadOnlyCollection<string> videoUrls)
    {
        return videoUrls.Aggregate(html, (current, url) => Replace(current, url, Placeholder));
    }

    public static string Remove(string html, string videoUrl)
    {
        return Replace(html, videoUrl, string.Empty);
    }

    private static string Replace(string html, string videoUrl, string replacement)
    {
        var pattern = $"<video\\b[^>]*\\bsrc=\"{Regex.Escape(videoUrl)}\"[^>]*>.*?</video>";
        return Regex.Replace(html, pattern, replacement, RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant);
    }
}
