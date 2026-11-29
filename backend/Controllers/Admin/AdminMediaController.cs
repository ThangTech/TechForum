using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Constants;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrator)]
[Route("api/admin/media")]
public sealed class AdminMediaController : ControllerBase
{
    private readonly IAdminMediaService mediaService;

    public AdminMediaController(IAdminMediaService mediaService)
    {
        this.mediaService = mediaService;
    }

    [HttpGet("pending")]
    public async Task<ActionResult<PagedResultDto<AdminMediaReviewDto>>> GetPending([FromQuery] AdminMediaQuery query, CancellationToken cancellationToken)
    {
        return Ok(await mediaService.GetPendingPageAsync(query, cancellationToken));
    }

    [HttpPost("{mediaId:guid}/approve")]
    public async Task<IActionResult> Approve(Guid mediaId, CancellationToken cancellationToken)
    {
        var result = await mediaService.ApproveAsync(mediaId, User.GetRequiredUserId(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{mediaId:guid}/reject")]
    public async Task<IActionResult> Reject(Guid mediaId, [FromBody] RejectMediaRequest request, CancellationToken cancellationToken)
    {
        var result = await mediaService.RejectAsync(mediaId, User.GetRequiredUserId(), request.Reason, cancellationToken);
        return this.ToActionResult(result);
    }
}
