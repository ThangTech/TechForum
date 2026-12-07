using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TechForum.Api.Constants;
using TechForum.Api.Localization;
using TechForum.Api.Models;
using TechForum.Api.Services;

namespace TechForum.Api.Middleware;

// Token hợp lệ vẫn bị từ chối khi quản trị viên đã khóa tài khoản hoặc security stamp đã đổi (ví dụ sau khi đổi mật khẩu).
public sealed class ActiveAccountMiddleware
{
    public const string CurrentUserItemKey = "TechForum.CurrentUser";

    private readonly RequestDelegate next;

    public ActiveAccountMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await next(context);
            return;
        }

        var user = await userManager.GetUserAsync(context.User);
        // Khóa tạm vì nhập sai mật khẩu chỉ chặn đăng nhập mới, không đá phiên đang dùng (xem AccountLockoutRules).
        var isLockedOut = user is not null && !AccountLockoutRules.IsTemporaryLock(user) &&
            await userManager.IsLockedOutAsync(user);
        var stampClaim = context.User.FindFirst(AuthClaimTypes.SecurityStamp)?.Value;
        var isCurrentSession = user is not null && !string.IsNullOrWhiteSpace(stampClaim) &&
            string.Equals(user.SecurityStamp, stampClaim, StringComparison.Ordinal);
        if (isCurrentSession && !isLockedOut)
        {
            // Để [RequireVerifiedEmail] đọc lại mà không phải truy vấn DB thêm lần nữa.
            context.Items[CurrentUserItemKey] = user;
            await next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(ProblemLanguage.Localize(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Phiên đăng nhập không còn hiệu lực",
            Detail = isLockedOut
                ? "Tài khoản đã bị quản trị viên khóa."
                : "Thông tin bảo mật đã thay đổi hoặc tài khoản không còn tồn tại. Vui lòng đăng nhập lại."
        }, context));
    }
}
