using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

// Tab "Câu trả lời" trên trang cá nhân: mới nhất (mặc định) hoặc điểm cao nhất.
public sealed class MemberAnswerQuery : PageQuery
{
    public MemberAnswerQuery()
    {
        PageSize = 10;
    }

    [RegularExpression("^(latest|top)$", ErrorMessage = "Kiểu sắp xếp chỉ hỗ trợ 'latest' hoặc 'top'.")]
    public string? Sort { get; init; }
}
