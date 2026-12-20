using System.Text.RegularExpressions;

namespace TechForum.Api.Services;

// Tìm những thành viên được nhắc tên trong câu trả lời. Trình soạn thảo ghi mỗi tên thành một liên kết:
// <a href="/members/{id}" data-type="mention">@Tên</a>
public static partial class MentionParser
{
    public static IReadOnlyList<string> FindUserIds(string html)
    {
        return LinkTag().Matches(html)
            .Select(match => match.Value)
            .Where(tag => tag.Contains("data-type=\"mention\"", StringComparison.Ordinal))
            .Select(tag => MemberLink().Match(tag))
            .Where(link => link.Success)
            .Select(link => link.Groups["id"].Value)
            .Distinct()
            .ToList();
    }

    [GeneratedRegex("<a [^>]*>", RegexOptions.CultureInvariant)]
    private static partial Regex LinkTag();

    [GeneratedRegex("href=\"/members/(?<id>[A-Za-z0-9-]+)\"", RegexOptions.CultureInvariant)]
    private static partial Regex MemberLink();
}
