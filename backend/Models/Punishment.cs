using TechForum.Api.Enums;

namespace TechForum.Api.Models;

public sealed class Punishment
{
    public Guid Id { get; set; }
    public required string UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public PunishmentType ActionType { get; set; }
    public required string Reason { get; set; }
    public required string AdministratorId { get; set; }
    public ApplicationUser Administrator { get; set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; set; }
    // Để trống nghĩa là vô thời hạn.
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    // Thời điểm quản trị viên gỡ trước hạn.
    public DateTimeOffset? EndedAtUtc { get; set; }
}
