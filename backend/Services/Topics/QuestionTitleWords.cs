using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// Tách tiêu đề câu hỏi thành các từ có nghĩa để so hai câu hỏi có giống nhau không.
public static partial class QuestionTitleWords
{
    // Những từ câu hỏi nào cũng có (đã bỏ dấu), giữ lại thì câu nào cũng giống câu nào.
    private static readonly HashSet<string> CommonWords =
    [
        "la", "gi", "nhu", "the", "nao", "sao", "tai", "vi", "lam", "cach", "khi", "trong", "cho", "cua", "va", "voi",
        "co", "khong", "bi", "duoc", "de", "thi", "ma", "nay", "cac", "nhung", "mot", "toi", "minh", "em", "ban", "moi",
        "nguoi", "giup", "hoi", "nen", "dung", "hay", "hoac", "o", "ve", "ra", "vao",
        "a", "an", "and", "are", "can", "do", "does", "for", "how", "i", "in", "is", "it", "my", "of", "on", "or", "should",
        "to", "use", "what", "when", "why", "with"
    ];

    public static HashSet<string> Split(string? title)
    {
        var words = Word().Matches(TopicSearchText.Normalize(title ?? string.Empty))
            .Select(match => match.Value)
            .Where(word => !CommonWords.Contains(word));
        return words.ToHashSet();
    }

    // Giữ "c#", "c++", "asp.net", "node.js" thành một từ.
    [GeneratedRegex(@"[\p{L}\p{N}]+(?:\.[\p{L}\p{N}]+)*[#+]*", RegexOptions.CultureInvariant)]
    private static partial Regex Word();
}
