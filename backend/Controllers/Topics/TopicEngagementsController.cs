using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Route("api/topics/{topicId:guid}")]
public sealed class TopicEngagementsController : ControllerBase
{
    private const string VisitorCookie = "TechForum.Visitor";

    private readonly ITopicEngagementService engagementService;

    public TopicEngagementsController(ITopicEngagementService engagementService)
    {
        this.engagementService = engagementService;
    }

    // 202: lượt xem được nhận và sẽ được ghi gộp sau (bài không công khai thì bị bỏ khi ghi), nên không chạm database.
    [HttpPost("view")]
    public IActionResult RecordView(Guid topicId)
    {
        var userId = User.GetUserIdOrNull();
        var visitorKey = userId is null ? GetOrCreateVisitorKey() : VisitorKeys.ForUser(userId);
        engagementService.RecordView(topicId, visitorKey);
        return Accepted();
    }

    [HttpPost("share")]
    [Authorize]
    public async Task<ActionResult<TopicEngagementDto>> RecordShare(Guid topicId, CancellationToken cancellationToken)
    {
        var result = await engagementService.RecordShareAsync(topicId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    private string GetOrCreateVisitorKey()
    {
        if (Request.Cookies.TryGetValue(VisitorCookie, out var existing) && Guid.TryParse(existing, out _))
        {
            return VisitorKeys.ForGuest(existing);
        }
        var value = Guid.NewGuid().ToString("N");
        Response.Cookies.Append(VisitorCookie, value, new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            MaxAge = TimeSpan.FromDays(365)
        });
        return VisitorKeys.ForGuest(value);
    }
}
