using TechForum.Api.Localization;

namespace TechForum.Api.Tests.Fakes;

// Thay cho TextLocalizer (cần HttpContext): luôn trả tiếng Việt, hoặc luôn dịch sang tiếng Anh.
public sealed class FixedLanguageText : ITextLocalizer
{
    public static readonly FixedLanguageText Vietnamese = new(false);
    public static readonly FixedLanguageText English = new(true);

    private FixedLanguageText(bool isEnglish)
    {
        IsEnglish = isEnglish;
    }

    public bool IsEnglish { get; }

    public string Text(string vietnamese)
    {
        return IsEnglish ? EnglishText.Translate(vietnamese) : vietnamese;
    }
}
