using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Route("api/statistics")]
public sealed class PublicStatisticsController : ControllerBase
{
    private readonly IPublicStatisticsService service;

    public PublicStatisticsController(IPublicStatisticsService service)
    {
        this.service = service;
    }

    [HttpGet]
    [OutputCache(PolicyName = PublicCache.PolicyName)]
    public async Task<ActionResult<PublicStatisticsDto>> Get(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAsync(cancellationToken));
    }
}
