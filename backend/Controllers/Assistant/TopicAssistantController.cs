using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Filters;
using TechForum.Api.Localization;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Authorize]
[RequireVerifiedEmail]
[Route("api/assistant/topics/{topicId:guid}")]
public sealed class TopicAssistantController : ControllerBase
{
    private readonly ITopicAssistantService assistantService;

    public TopicAssistantController(ITopicAssistantService assistantService)
    {
        this.assistantService = assistantService;
    }

    [HttpPost("ask")]
    public async Task<ActionResult<AssistantReplyDto>> Ask(Guid topicId, [FromBody] AskAssistantRequest request, CancellationToken cancellationToken)
    {
        var result = await assistantService.AskAsync(topicId, User.GetRequiredUserId(), request, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("summary")]
    public async Task<ActionResult<AssistantReplyDto>> Summarize(Guid topicId, CancellationToken cancellationToken)
    {
        var inEnglish = RequestLanguage.IsEnglish(HttpContext);
        var result = await assistantService.SummarizeAsync(topicId, User.GetRequiredUserId(), inEnglish, cancellationToken);
        return this.ToActionResult(result);
    }
}
