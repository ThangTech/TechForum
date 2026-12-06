using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface IRankingService
{
    Task<RankingDto<RankedTopicDto>> GetTopicsAsync(TopicRankingQuery query, CancellationToken cancellationToken);

    Task<RankingDto<RankedAuthorDto>> GetAuthorsAsync(RankingQuery query, CancellationToken cancellationToken);
}
