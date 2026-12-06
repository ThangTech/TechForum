using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IAuthorSuggestionService
{
    // viewerId null là khách: chỉ có tác giả nổi bật.
    Task<IReadOnlyList<AuthorSuggestionDto>> GetAsync(string? viewerId, int limit, CancellationToken cancellationToken);
}
