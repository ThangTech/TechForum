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

    [HttpGet("{id:guid}")]
    [OutputCache(PolicyName = PublicCache.PolicyName)]
    public async Task<ActionResult<TagDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var tag = await tagService.GetActiveByIdAsync(id, cancellationToken);
        if (tag is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Không tìm thấy thẻ",
                Detail = $"Không có thẻ đang hoạt động với mã {id}."
            });
        }

        return Ok(tag);
    }
}
