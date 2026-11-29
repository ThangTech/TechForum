using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// Bỏ thẻ <video> khỏi nội dung đã làm sạch: video chờ duyệt (với người đọc khác tác giả) và video bị gỡ. Như các
// trang lớn, người đọc không thấy khung chờ nào, video chỉ đơn giản là chưa có cho tới khi được duyệt.
// Nội dung đi qua HtmlSanitizer trước khi lưu nên thẻ luôn có dạng <video ... src="địa chỉ" ...></video>.
public static class PendingVideoHtml
{
    public static string Hide(string html, IReadOnlyCollection<string> videoUrls)
    {
        return videoUrls.Aggregate(html, (current, url) => Replace(current, url, string.Empty));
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
