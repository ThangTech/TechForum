using Ganss.Xss;

namespace TechForum.Api.Services;

public sealed class ContentSanitizer : IContentSanitizer
{
    private readonly HtmlSanitizer sanitizer;

    public ContentSanitizer(MediaUrlRules mediaUrlRules)
    {
        var options = new HtmlSanitizerOptions();
        options.AllowedTags.Clear();
        options.AllowedAttributes.Clear();
        options.UriAttributes.Clear();
        options.AllowedSchemes.Clear();
        AddAll(options.AllowedTags,
        [
            "p", "br", "hr", "h2", "h3", "h4", "strong", "em", "u", "s",
            "ul", "ol", "li", "blockquote", "pre", "code", "a", "span",
            "img", "video", "source",
            // Bảng: chỉ cấu trúc và gộp ô. Không nhận style, nên độ rộng cột hay màu ô do trang quyết định.
            "table", "colgroup", "col", "thead", "tbody", "tr", "th", "td",
            // Chữ tô sáng, và nội dung của mục trong danh sách có ô tích (<li data-type="taskItem"><div>...</div></li>).
            // Ô tích thật (label, input) không được nhận: trang vẽ ô theo data-checked, nên bài không có ô nhập liệu nào.
            "mark", "div"
        ]);
        AddAll(options.AllowedAttributes,
        [
            "href", "title", "class", "src", "alt", "controls", "preload", "playsinline",
            "colspan", "rowspan", "data-type", "data-checked"
        ]);
        AddAll(options.UriAttributes, ["href", "src"]);
        AddAll(options.AllowedSchemes, ["http", "https"]);
        sanitizer = new HtmlSanitizer(options);
        sanitizer.FilterUrl += (_, eventArgs) =>
        {
            if ((eventArgs.Tag.LocalName == "img" || eventArgs.Tag.LocalName == "video" || eventArgs.Tag.LocalName == "source") &&
                !mediaUrlRules.IsTopicMediaUrl(eventArgs.OriginalUrl))
            {
                eventArgs.SanitizedUrl = null;
            }
        };
    }

    public string Sanitize(string html) => sanitizer.Sanitize(html);

    private static void AddAll(ISet<string> target, IEnumerable<string> values)
    {
        foreach (var value in values)
        {
            target.Add(value);
        }
    }
}
