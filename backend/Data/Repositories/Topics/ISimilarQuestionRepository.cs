using TechForum.Api.Dtos;

namespace TechForum.Api.Data.Repositories;

public interface ISimilarQuestionRepository
{
    // Các câu hỏi công khai có chứa ít nhất một từ, câu chứa nhiều từ nhất đứng trước.
    Task<IReadOnlyList<SimilarQuestionDto>> GetCandidatesAsync(
        IReadOnlyList<string> words,
        int limit,
        CancellationToken cancellationToken);
}
