using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface ICreatorStatsService
{
    Task<CreatorOverviewDto> GetOverviewAsync(string authorId, int days, CancellationToken cancellationToken);

    Task<PagedResultDto<CreatorTopicDto>> GetTopicsAsync(
        string authorId,
        CreatorTopicQuery query,
        CancellationToken cancellationToken);
}
