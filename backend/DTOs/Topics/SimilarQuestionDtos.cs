using System.ComponentModel.DataAnnotations;

namespace TechForum.Api.Dtos;

public sealed record SimilarQuestionDto(
    Guid Id,
    string Title,
    int AnswerCount,
    bool IsSolved);

public sealed class SimilarQuestionQuery
{
    [StringLength(200, ErrorMessage = "Tiêu đề quá dài.")]
    public string? Title { get; init; }
}
