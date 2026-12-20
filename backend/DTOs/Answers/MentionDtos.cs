using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

public sealed record MentionCandidateDto(string Id, string DisplayName, string? AvatarUrl);

public sealed class MentionQuery
{
    [StringLength(50, ErrorMessage = "Từ khóa quá dài.")]
    public string? Keyword { get; init; }
}
