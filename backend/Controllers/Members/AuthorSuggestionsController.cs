using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Route("api/author-suggestions")]
public sealed class AuthorSuggestionsController : ControllerBase
{
    private readonly IAuthorSuggestionService service;

    public AuthorSuggestionsController(IAuthorSuggestionService service)
    {
        this.service = service;
    }

    // Không bắt đăng nhập. Bộ nhớ đệm công khai chỉ dùng cho khách; thành viên luôn nhận danh sách tính riêng.
    [HttpGet]
    [OutputCache(PolicyName = PublicCache.PolicyName)]
    public async Task<ActionResult<IReadOnlyList<AuthorSuggestionDto>>> Get(
        [FromQuery] AuthorSuggestionQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetAsync(User.GetUserIdOrNull(), query.Limit, cancellationToken));
    }
}
