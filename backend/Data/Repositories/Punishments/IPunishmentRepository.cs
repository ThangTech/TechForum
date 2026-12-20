using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public interface IPunishmentRepository
{
    Task<Punishment?> GetActiveMuteAsync(string userId, DateTimeOffset now, CancellationToken cancellationToken);

    // Mới nhất trước, kèm tên quản trị viên.
    Task<IReadOnlyList<Punishment>> GetHistoryAsync(string userId, CancellationToken cancellationToken);
}
