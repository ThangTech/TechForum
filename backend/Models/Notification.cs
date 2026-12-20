namespace TechForum.Api.Models;

public sealed class Notification
{
    public Guid Id { get; set; }
    public required string UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public required string Type { get; set; }
    public required string Title { get; set; }
    public required string Message { get; set; }
    public required string Link { get; set; }
    public required string SourceKey { get; set; }
    // Các sự kiện cùng GroupKey được gộp vào một thông báo khi chưa đọc. Để trống thì không gộp.
    public string? GroupKey { get; set; }
    public List<NotificationActor> Actors { get; set; } = [];
    // Thời điểm của sự kiện mới nhất trong thông báo.
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? ReadAtUtc { get; set; }
}
