using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TechForum.Api.Extensions;
using TechForum.Api.Services;

namespace TechForum.Api.Filters;

// Gắn lên action viết nội dung (bài viết, câu trả lời, tải tệp). Không chặn mọi POST/PUT, vì người bị cấm đăng bài
// vẫn cần đăng xuất, đổi mật khẩu, báo cáo và đánh dấu thông báo đã đọc.
[AttributeUsage(AttributeTargets.Method)]
public sealed class RequireNotMutedAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var userId = httpContext.User.GetUserIdOrNull();
        if (userId is null)
        {
            return;
        }

        var punishmentService = httpContext.RequestServices.GetRequiredService<IPunishmentService>();
        var mute = await punishmentService.GetActiveMuteAsync(userId, httpContext.RequestAborted);
        if (mute is null)
        {
            return;
        }

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status403Forbidden,
            Title = "Bạn đang bị cấm đăng bài",
            Detail = $"Thời hạn được ghi ở thanh thông báo đầu trang. Lý do: {mute.Reason}"
        })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}
