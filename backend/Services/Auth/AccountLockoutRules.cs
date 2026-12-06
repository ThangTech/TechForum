using TechForum.Api.Models;

namespace TechForum.Api.Services;

// Nhập sai mật khẩu nhiều lần liên tiếp thì tài khoản bị khóa tạm. Dùng chung cho cấu hình Identity (Program.cs)
// và lời nhắn khi đăng nhập, để hai chỗ luôn khớp số.
public static class AccountLockoutRules
{
    public const int MaxFailedAttempts = 5;
    public const int LockoutMinutes = 15;

    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(LockoutMinutes);

    // Khóa tạm do nhập sai không có lý do; khóa của quản trị viên (và tài khoản đã xóa) luôn có LockReason.
    public static bool IsTemporaryLock(ApplicationUser user) => user.LockReason is null;

    // Số phút còn phải chờ, làm tròn lên và ít nhất 1 phút.
    public static int MinutesLeft(DateTimeOffset? lockoutEndUtc, DateTimeOffset nowUtc)
    {
        if (lockoutEndUtc is null)
        {
            return LockoutMinutes;
        }

        return Math.Max(1, (int)Math.Ceiling((lockoutEndUtc.Value - nowUtc).TotalMinutes));
    }
}
