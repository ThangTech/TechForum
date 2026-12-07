namespace TechForum.Api.Localization;

public sealed class TextLocalizer : ITextLocalizer
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public TextLocalizer(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public bool IsEnglish => RequestLanguage.IsEnglish(httpContextAccessor.HttpContext);

    public string Text(string vietnamese)
    {
        return RequestLanguage.Text(httpContextAccessor.HttpContext, vietnamese);
    }
}
