using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/similar-questions")]
public sealed class SimilarQuestionsController : ControllerBase
{
    private readonly ISimilarQuestionService service;

    public SimilarQuestionsController(ISimilarQuestionService service)
    {
        this.service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SimilarQuestionDto>>> Get(
        [FromQuery] SimilarQuestionQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await service.FindAsync(query.Title, cancellationToken));
    }
}
