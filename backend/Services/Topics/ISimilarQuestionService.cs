using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface ISimilarQuestionService
{
    Task<IReadOnlyList<SimilarQuestionDto>> FindAsync(string? title, CancellationToken cancellationToken);
}
