using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Dtos;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/punishments")]
public sealed class PunishmentsController : ControllerBase
{
    private readonly IPunishmentService punishmentService;

    public PunishmentsController(IPunishmentService punishmentService)
    {
        this.punishmentService = punishmentService;
    }

    // 204 khi không bị cấm đăng bài.
    [HttpGet("my-mute")]
    public async Task<ActionResult<MuteDto>> GetMyMute(CancellationToken cancellationToken)
    {
        var mute = await punishmentService.GetActiveMuteAsync(User.GetRequiredUserId(), cancellationToken);
        return mute is null ? NoContent() : Ok(mute);
    }
}
