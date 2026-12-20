using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IPunishmentService
{
    // Trả về null khi thành viên không bị cấm đăng bài.
    Task<MuteDto?> GetActiveMuteAsync(string userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PunishmentDto>> GetHistoryAsync(string userId, CancellationToken cancellationToken);
}
