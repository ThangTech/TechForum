using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/topics/{topicId:guid}/mentions")]
public sealed class MentionsController : ControllerBase
{
    private readonly IMentionService mentionService;

    public MentionsController(IMentionService mentionService)
    {
        this.mentionService = mentionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MentionCandidateDto>>> Search(
        Guid topicId,
        [FromQuery] MentionQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await mentionService.SearchAsync(topicId, User.GetRequiredUserId(), query.Keyword, cancellationToken));
    }
}
