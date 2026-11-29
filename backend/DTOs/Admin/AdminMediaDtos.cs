using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

// Một video trong hàng chờ "Duyệt media": xem trực tiếp được, kèm người đăng và bài chứa nó.
public sealed record AdminMediaReviewDto(
    Guid Id,
    string Url,
    string ContentType,
    long Length,
    DateTimeOffset CreatedAtUtc,
    TopicAuthorDto Uploader,
    AdminMediaTopicDto Topic);

public sealed record AdminMediaTopicDto(Guid Id, string Title);

public sealed class AdminMediaQuery : PageQuery
{
}

public sealed class RejectMediaRequest
{
    [Required(ErrorMessage = "Vui lòng nhập lý do gỡ video.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Lý do phải từ 5 đến 300 ký tự.")]
    public string Reason { get; init; } = string.Empty;
}
