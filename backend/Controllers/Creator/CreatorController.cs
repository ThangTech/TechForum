using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

// Trung tâm sáng tác: chỉ chủ nội dung xem số liệu của mình, nên không dùng output cache.
[ApiController]
[Authorize]
[Route("api/creator")]
public sealed class CreatorController : ControllerBase
{
    private readonly ICreatorStatsService creatorStatsService;

    public CreatorController(ICreatorStatsService creatorStatsService)
    {
        this.creatorStatsService = creatorStatsService;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<CreatorOverviewDto>> GetOverview([FromQuery] CreatorRangeQuery query, CancellationToken cancellationToken)
    {
        return Ok(await creatorStatsService.GetOverviewAsync(User.GetRequiredUserId(), query.Days, cancellationToken));
    }

    [HttpGet("topics")]
    public async Task<ActionResult<PagedResultDto<CreatorTopicDto>>> GetTopics([FromQuery] CreatorTopicQuery query, CancellationToken cancellationToken)
    {
        return Ok(await creatorStatsService.GetTopicsAsync(User.GetRequiredUserId(), query, cancellationToken));
    }
}
