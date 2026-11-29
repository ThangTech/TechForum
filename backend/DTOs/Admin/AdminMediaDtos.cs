using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

// Một video trong hàng chờ "Duyệt media": xem trực tiếp được, kèm người đăng và bài chứa nó.
public sealed record AdminMediaReviewDto(
    Guid Id,
    string Url,
    string ContentType,
    long Length,
    DateTimeOffset CreatedAtUtc,
    // Kết luận của máy quét khi nó không tự quyết được (null khi máy chưa quét hoặc chưa bật).
    string? AutoReviewNote,
    TopicAuthorDto Uploader,
    AdminMediaTopicDto Topic);

// IsAwaitingReview: bài mới đang chờ video này để lên; false là video thêm vào bài đã đăng.
public sealed record AdminMediaTopicDto(Guid Id, string Title, bool IsAwaitingReview);

public sealed class AdminMediaQuery : PageQuery
{
}

public sealed class RejectMediaRequest
{
    [Required(ErrorMessage = "Vui lòng nhập lý do gỡ video.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Lý do phải từ 5 đến 300 ký tự.")]
    public string Reason { get; init; } = string.Empty;
}
