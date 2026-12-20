namespace TechForum.Api.Dtos;

public sealed record MuteDto(string Reason, DateTimeOffset? ExpiresAtUtc);

public sealed record PunishmentDto(
    Guid Id,
    string ActionType,
    string Reason,
    string AdministratorName,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ExpiresAtUtc,
    DateTimeOffset? EndedAtUtc);
