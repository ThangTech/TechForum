namespace TechForum.Api.Models;

// Một người trong thông báo gộp ("A và 3 người khác..."), để mỗi người chỉ được đếm một lần.
public sealed class NotificationActor
{
    public Guid NotificationId { get; set; }
    public required string UserId { get; set; }
}
