using Microsoft.Net.Http.Headers;

namespace TechForum.Api.Localization;

// Ngôn ngữ của câu trả lời: tiếng Anh khi header Accept-Language ưu tiên "en", còn lại là tiếng Việt (mặc định).
// Trang web gửi header này theo ngôn ngữ người dùng chọn; khu quản trị luôn gửi "vi".
public static class RequestLanguage
{
    public const string Vietnamese = "vi";
    public const string English = "en";

    private const string ItemKey = "TechForum.Language";

    // Đọc một lần mỗi request rồi giữ trong HttpContext.Items. Không có request (job chạy nền) thì là tiếng Việt.
    public static string Of(HttpContext? context)
    {
        if (context is null)
        {
            return Vietnamese;
        }
        if (context.Items.TryGetValue(ItemKey, out var saved) && saved is string language)
        {
            return language;
        }

        language = Parse(context.Request.Headers.AcceptLanguage.ToString());
        context.Items[ItemKey] = language;
        return language;
    }

    public static bool IsEnglish(HttpContext? context)
    {
        return Of(context) == English;
    }

    // Câu tiếng Việt của API, đổi sang tiếng Anh nếu request muốn tiếng Anh.
    public static string Text(HttpContext? context, string vietnamese)
    {
        return IsEnglish(context) ? EnglishText.Translate(vietnamese) : vietnamese;
    }

    // "en-US,en;q=0.9,vi;q=0.8" -> "en": lấy ngôn ngữ được hỗ trợ có q cao nhất, cùng q thì theo thứ tự trong header.
    public static string Parse(string? header)
    {
        if (string.IsNullOrWhiteSpace(header) ||
            !StringWithQualityHeaderValue.TryParseList([header], out var values))
        {
            return Vietnamese;
        }

        foreach (var value in values.Where(value => value.Quality is null or > 0).OrderByDescending(value => value.Quality ?? 1))
        {
            var primary = value.Value.Value?.Split('-')[0];
            if (string.Equals(primary, English, StringComparison.OrdinalIgnoreCase))
            {
                return English;
            }
            if (string.Equals(primary, Vietnamese, StringComparison.OrdinalIgnoreCase))
            {
                return Vietnamese;
            }
        }
        return Vietnamese;
    }
}
