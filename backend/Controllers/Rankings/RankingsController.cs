using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using TechForum.Api.Dtos;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Route("api/rankings")]
public sealed class RankingsController : ControllerBase
{
    private readonly IRankingService service;

    public RankingsController(IRankingService service)
    {
        this.service = service;
    }

    [HttpGet("topics")]
    [OutputCache(PolicyName = PublicCache.PolicyName)]
    public async Task<ActionResult<RankingDto<RankedTopicDto>>> GetTopics(
        [FromQuery] TopicRankingQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetTopicsAsync(query, cancellationToken));
    }

    [HttpGet("authors")]
    [OutputCache(PolicyName = PublicCache.PolicyName)]
    public async Task<ActionResult<RankingDto<RankedAuthorDto>>> GetAuthors(
        [FromQuery] RankingQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetAuthorsAsync(query, cancellationToken));
    }
}
