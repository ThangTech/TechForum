using System.Collections.Frozen;
using System.Text;
using System.Text.RegularExpressions;

namespace TechForum.Api.Localization;

// Dịch câu tiếng Việt của API sang tiếng Anh theo bảng EnglishCatalog. Khóa là chính câu tiếng Việt trong code
// (như gettext), nên service vẫn viết câu tiếng Việt như cũ và chỉ chỗ trả về cho người dùng mới gọi dịch.
//
// Câu có phần thay đổi (số, tên bài) ghi khóa bằng {0}, {1}... theo thứ tự xuất hiện. Bản tiếng Anh dùng:
//   {0}            chép nguyên phần đó (tên bài, tên người, lý do quản trị viên tự viết)
//   {0:t}          dịch tiếp phần đó (vd "5 phút" trong "Vui lòng chờ 5 phút rồi ...")
//   {0:tl}         dịch tiếp rồi viết thường chữ đầu ("Bài viết" -> "post" giữa câu)
//   {0|one|other}  chọn chữ số ít / số nhiều theo số ở {0}
// Câu không có trong bảng được giữ nguyên: thiếu bản dịch thì người dùng vẫn đọc được bằng tiếng Việt.
public static partial class EnglishText
{
    // Đủ cho "Vui lòng chờ {0:t}" lồng "{0} phút"; chặn vòng lặp nếu bảng lỡ có câu dịch ra chính nó.
    private const int MaxDepth = 3;

    private static readonly FrozenDictionary<string, string> Exact;
    private static readonly Template[] Templates;
    private static readonly FrozenSet<string> Keys;

    static EnglishText()
    {
        var exact = new Dictionary<string, string>(StringComparer.Ordinal);
        var templates = new List<Template>();
        foreach (var (vietnamese, english) in EnglishCatalog.Entries())
        {
            if (KeyPlaceholder().IsMatch(vietnamese))
            {
                templates.Add(new Template(ToPattern(vietnamese), english, KeyPlaceholder().Replace(vietnamese, string.Empty).Length));
            }
            else
            {
                exact.Add(vietnamese, english);
            }
        }

        Exact = exact.ToFrozenDictionary(StringComparer.Ordinal);
        Keys = EnglishCatalog.Entries().Select(entry => entry.Vietnamese).ToFrozenSet(StringComparer.Ordinal);
        // Mẫu nhiều chữ cố định hơn thì cụ thể hơn, nên thử trước ("{0} giây" không được nuốt câu dài).
        Templates = templates.OrderByDescending(template => template.LiteralLength).ToArray();
    }

    public static string Translate(string text)
    {
        return Translate(text, 0);
    }

    private static string Translate(string text, int depth)
    {
        // Giữ khoảng trắng hai đầu (câu ghép như " Giới hạn được nới ...").
        var start = 0;
        var end = text.Length;
        while (start < end && char.IsWhiteSpace(text[start])) start++;
        while (end > start && char.IsWhiteSpace(text[end - 1])) end--;
        if (start == end)
        {
            return text;
        }

        return text[..start] + TranslateCore(text[start..end], depth) + text[end..];
    }

    private static string TranslateCore(string text, int depth)
    {
        if (Exact.TryGetValue(text, out var english))
        {
            return english;
        }
        // "bài viết" viết thường (ghép giữa câu) dùng bản dịch của "Bài viết".
        if (char.IsLower(text[0]) &&
            Exact.TryGetValue(char.ToUpperInvariant(text[0]) + text[1..], out var capitalised))
        {
            return char.ToLowerInvariant(capitalised[0]) + capitalised[1..];
        }
        if (depth >= MaxDepth)
        {
            return text;
        }

        foreach (var template in Templates)
        {
            Match match;
            try
            {
                match = template.Pattern.Match(text);
            }
            catch (RegexMatchTimeoutException)
            {
                continue;
            }
            if (match.Success)
            {
                return Fill(template.English, match, depth);
            }
        }
        return text;
    }

    private static string Fill(string english, Match match, int depth)
    {
        return EnglishPlaceholder().Replace(english, placeholder =>
        {
            var value = match.Groups["p" + placeholder.Groups["index"].Value].Value;
            if (placeholder.Groups["one"].Success)
            {
                return value.Trim() == "1" ? placeholder.Groups["one"].Value : placeholder.Groups["other"].Value;
            }
            if (!placeholder.Groups["translate"].Success)
            {
                return value;
            }
            var translated = Translate(value, depth + 1);
            return placeholder.Groups["translate"].Value == ":tl" && translated.Length > 0
                ? char.ToLowerInvariant(translated[0]) + translated[1..]
                : translated;
        });
    }

    // "Vui lòng chờ {0} rồi {1}." -> ^Vui\ lòng\ chờ\ (?<p0>.*?)\ rồi\ (?<p1>.*?)\.$
    private static Regex ToPattern(string key)
    {
        var pattern = new StringBuilder("^");
        var last = 0;
        foreach (Match placeholder in KeyPlaceholder().Matches(key))
        {
            pattern.Append(Regex.Escape(key[last..placeholder.Index]));
            pattern.Append("(?<p").Append(placeholder.Groups[1].Value).Append(">.*?)");
            last = placeholder.Index + placeholder.Length;
        }
        pattern.Append(Regex.Escape(key[last..])).Append('$');
        return new Regex(pattern.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
    }

    // Khóa có câu này không (để test kiểm tra mọi câu tiếng Việt người dùng thấy đều đã có bản dịch).
    public static bool HasKey(string vietnamese)
    {
        return Keys.Contains(vietnamese);
    }

    [GeneratedRegex(@"\{(\d+)\}")]
    private static partial Regex KeyPlaceholder();

    [GeneratedRegex(@"\{(?<index>\d+)(?:(?<translate>:tl?)|\|(?<one>[^|}]*)\|(?<other>[^}]*))?\}")]
    private static partial Regex EnglishPlaceholder();

    private sealed record Template(Regex Pattern, string English, int LiteralLength);
}
