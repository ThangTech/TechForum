using System.Net;
using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// Đoạn chữ ngắn lấy từ HTML đã làm sạch (bỏ thẻ, gộp khoảng trắng, cắt ở ranh giới từ).
public static partial class HtmlExcerpt
{
    public static string Create(string html, int maxLength)
    {
        // Thẻ khối (đoạn, dòng, ô bảng) thành khoảng trắng để chữ của hai đoạn không dính vào nhau.
        var text = WebUtility.HtmlDecode(Tag().Replace(html, " "));
        text = Spaces().Replace(text, " ").Trim();
        if (text.Length == 0)
        {
            return ImageTag().IsMatch(html) ? "[Ảnh]" : string.Empty;
        }
        if (text.Length <= maxLength)
        {
            return text;
        }

        var cut = text[..maxLength];
        var lastSpace = cut.LastIndexOf(' ');
        return (lastSpace > maxLength / 2 ? cut[..lastSpace] : cut).TrimEnd() + "…";
    }

    [GeneratedRegex("<[^>]+>", RegexOptions.CultureInvariant)]
    private static partial Regex Tag();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex Spaces();

    [GeneratedRegex(@"<img\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ImageTag();
}
