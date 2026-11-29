using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// Bỏ thẻ <img> hoặc <video> khỏi nội dung đã làm sạch: tệp chờ duyệt (với người đọc khác tác giả) và tệp bị gỡ. Như
// các trang lớn, người đọc không thấy khung chờ nào, ảnh hay video chỉ đơn giản là chưa có cho tới khi được duyệt.
// Nội dung đi qua HtmlSanitizer trước khi lưu nên thẻ luôn có dạng <img ... src="địa chỉ" ...> hoặc
// <video ... src="địa chỉ" ...></video>.
public static class PendingMediaHtml
{
    public static string Hide(string html, IEnumerable<string> mediaUrls)
    {
        return mediaUrls.Aggregate(html, Remove);
    }

    public static string Remove(string html, string mediaUrl)
    {
        var src = $"\\bsrc=\"{Regex.Escape(mediaUrl)}\"";
        const RegexOptions options = RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.CultureInvariant;
        html = Regex.Replace(html, $"<video\\b[^>]*{src}[^>]*>.*?</video>", string.Empty, options);
        return Regex.Replace(html, $"<img\\b[^>]*{src}[^>]*>", string.Empty, options);
    }
}
