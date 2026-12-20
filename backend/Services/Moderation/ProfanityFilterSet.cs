using System.Text;
using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// The list of banned words turned into patterns, and the work of replacing them by "***" in a text.
// It does not touch the database or the cache, so it can be tested alone.
//
// A text is cleaned in two steps:
//
// 1. The words as they are written in the list.
//    - a word is found only as a whole word ("category" is not hit by a banned "cat"), whatever the case of the text;
//    - accents count: "cặp" is banned but "cap" is not, unless "cap" is in the list. Taking the accents away would
//      turn a common word into a banned one, for example the common "cáp" into the banned "cặp".
//
// 2. The words that the writer has hidden (see EvasionPattern): letters apart "f.o.o.b.a.r" or "f o o b a r", letters repeated
//    "foooobar", signs in place of letters "f0ob4r" "b@zqux", a star in place of a letter "fo*bar" "f**bar". A word is
//    only taken here when something is hidden: "cap" with no sign and no repeat is the normal way to write "cặp"
//    without accents and is left alone, and a word of two letters ("đỏ", which without accents is "do") is never
//    taken for repeating.
//
// In HTML only the text between tags is changed, never a tag, an attribute or an entity (a link or an image address
// stays as it is).
public sealed class ProfanityFilterSet
{
    public const string Mask = "***";

    // Các phần lẻ khi tách là thẻ và thực thể ("&nbsp;"), được giữ nguyên.
    private static readonly Regex HtmlTagOrEntity =
        new(@"(<[^>]*>|&#?[A-Za-z0-9]+;)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex Spaces = new(@"\s+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    // Có dấu ngoặc nên khi tách, các khoảng trắng cũng được giữ lại.
    private static readonly Regex SpacesKept = new(@"(\s+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private const string BeforeWord = @"(?<![\p{L}\p{N}\p{M}])(?:";
    private const string AfterWord = @")(?![\p{L}\p{N}\p{M}])";

    private readonly Regex? exactPattern;
    private readonly Regex? hiddenPattern;
    // Theo thứ tự các nhóm của hiddenPattern: từ không dấu.
    private readonly IReadOnlyList<string> hiddenWords = [];

    public ProfanityFilterSet(IEnumerable<string> words)
    {
        var normalized = words
            .Select(NormalizeWord)
            .Where(word => word.Length > 0)
            .Distinct(StringComparer.Ordinal)
            // The longest first, so "dịp này" wins over "dịp".
            .OrderByDescending(word => word.Length)
            .ToList();
        WordCount = normalized.Count;
        if (normalized.Count == 0) return;

        // Regex.Escape viết khoảng trắng thành "\ ": khoảng trắng trong cụm từ nhận cả nhiều khoảng trắng hoặc xuống dòng.
        var alternatives = string.Join("|", normalized.Select(word => Regex.Escape(word).Replace("\\ ", "\\s+", StringComparison.Ordinal)));
        exactPattern = CreateRegex(alternatives);

        var folded = normalized
            .Select(EvasionPattern.Fold)
            .Where(EvasionPattern.CanBeHidden)
            .Distinct(StringComparer.Ordinal)
            .OrderByDescending(word => word.Length)
            .ToList();
        if (folded.Count == 0) return;

        hiddenWords = folded;
        // Mỗi từ có một nhóm có tên, để biết đã tìm thấy từ nào khi thay.
        hiddenPattern = CreateRegex(string.Join("|", folded.Select((word, index) => $"(?<w{index}>{EvasionPattern.Build(word)})")));
    }

    public int WordCount { get; }

    // Dạng lưu và so sánh: bỏ khoảng trắng hai đầu, một khoảng trắng giữa các từ, chữ thường,
    // và dấu viết liền với chữ (một ký tự).
    public static string NormalizeWord(string word)
    {
        return string.Join(' ', word.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();
    }

    public string Apply(string text, bool isHtml)
    {
        if (exactPattern is null || text.Length == 0) return text;
        if (!isHtml) return MaskText(text);

        var pieces = HtmlTagOrEntity.Split(text);
        for (var index = 0; index < pieces.Length; index += 2)
        {
            pieces[index] = MaskText(pieces[index]);
        }
        return string.Concat(pieces);
    }

    private static Regex CreateRegex(string alternatives)
    {
        return new(
            BeforeWord + alternatives + AfterWord,
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(1));
    }

    private string MaskText(string text)
    {
        if (text.Length == 0) return text;
        // Văn bản gõ dấu tách rời sẽ không khớp với từ đã lưu ở dạng dấu liền, nên chuẩn hóa trước.
        var composed = text.IsNormalized(NormalizationForm.FormC) ? text : text.Normalize(NormalizationForm.FormC);

        var masked = ReplaceSafely(exactPattern!, composed, match => Mask);
        return hiddenPattern is null ? masked : ReplaceSafely(hiddenPattern, masked, ReplaceHiddenWord);
    }

    // Văn bản quét quá lâu thì để nguyên: thà bỏ lọt một văn bản còn hơn làm hỏng việc đăng bài.
    private static string ReplaceSafely(Regex pattern, string text, MatchEvaluator evaluator)
    {
        try
        {
            return pattern.Replace(text, evaluator);
        }
        catch (RegexMatchTimeoutException)
        {
            return text;
        }
    }

    private string ReplaceHiddenWord(Match match)
    {
        var word = FindWord(match);
        var written = match.Value;

        // Chỉ có sao và ký hiệu thì không phải một từ: "***" (chính chuỗi che) hay "a * b" phải giữ nguyên.
        if (written.Count(char.IsLetterOrDigit) < 2) return written;
        if (IsNormalWordsSideBySide(word, written)) return MaskEachWord(written);

        // Only letters (and the spaces of a phrase), so nothing is hidden by a sign: the word may be a normal word
        // written without accents ("cac" for "các") or with a letter repeated ("đii" for "đi").
        if (written.All(character => char.IsLetter(character) || char.IsWhiteSpace(character) ||
            char.GetUnicodeCategory(character) == System.Globalization.UnicodeCategory.NonSpacingMark))
        {
            // The same letters, only the accents are missing or different ("dip nay" for "dịp này").
            if (Spaces.Replace(EvasionPattern.Fold(written), " ") == word) return written;
            // Từ hai chữ cái quá ngắn để phân biệt lặp chữ với từ bình thường.
            if (word.Count(character => character != ' ') <= 2) return written;
        }
        return Mask;
    }

    // Các từ bình thường đứng cạnh nhau có thể vô tình ghép thành từ cấm ("tô mì" và "tồmi"). Dấu cách chỉ là cách che giấu
    // khi từng chữ cái bị tách rời ("t ồ m i") hoặc khi ghép lại thì đúng y từ cấm ("tồ mi").
    private bool IsNormalWordsSideBySide(string word, string written)
    {
        var pieces = written.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (pieces.Length <= word.Split(' ').Length) return false;

        var isSpelledOut = pieces.All(piece => piece.Count(char.IsLetterOrDigit) <= 1);
        var isBannedWordCut = exactPattern!.IsMatch(string.Concat(pieces));
        return !isSpelledOut && !isBannedWordCut;
    }

    // Cả cụm thì bình thường, nhưng một từ trong đó vẫn có thể bị che giấu ("t.ồ.m.i"), nên xét lại từng từ.
    private string MaskEachWord(string written)
    {
        var pieces = SpacesKept.Split(written).Select(piece => ReplaceSafely(hiddenPattern!, piece, ReplaceHiddenWord));
        return string.Concat(pieces);
    }

    private string FindWord(Match match)
    {
        for (var index = 0; index < hiddenWords.Count; index++)
        {
            if (match.Groups[$"w{index}"].Success) return hiddenWords[index];
        }
        return string.Empty;
    }
}
