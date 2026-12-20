using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public sealed class PunishmentService : IPunishmentService
{
    private readonly IPunishmentRepository punishmentRepository;
    private readonly TimeProvider timeProvider;

    public PunishmentService(IPunishmentRepository punishmentRepository, TimeProvider timeProvider)
    {
        this.punishmentRepository = punishmentRepository;
        this.timeProvider = timeProvider;
    }

    public async Task<MuteDto?> GetActiveMuteAsync(string userId, CancellationToken cancellationToken)
    {
        var mute = await punishmentRepository.GetActiveMuteAsync(userId, timeProvider.GetUtcNow(), cancellationToken);
        if (mute is null)
        {
            return null;
        }

        return new MuteDto(mute.Reason, mute.ExpiresAtUtc);
    }

    public async Task<IReadOnlyList<PunishmentDto>> GetHistoryAsync(string userId, CancellationToken cancellationToken)
    {
        var punishments = await punishmentRepository.GetHistoryAsync(userId, cancellationToken);
        return punishments
            .Select(item => new PunishmentDto(
                item.Id,
                item.ActionType.ToString(),
                item.Reason,
                item.Administrator.DisplayName,
                item.CreatedAtUtc,
                item.ExpiresAtUtc,
                item.EndedAtUtc))
            .ToList();
    }
}
