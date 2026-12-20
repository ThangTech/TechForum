using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Route("api/tags")]
public sealed class TagsController : ControllerBase
{
    private readonly ITagService tagService;

    public TagsController(ITagService tagService)
    {
        this.tagService = tagService;
    }

    [HttpGet]
    [OutputCache(PolicyName = PublicCache.PolicyName)]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await tagService.GetActiveAsync(cancellationToken));
    }
}
