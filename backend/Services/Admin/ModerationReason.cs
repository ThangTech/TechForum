using System.Diagnostics.CodeAnalysis;

namespace TechForum.Api.Services;

// Lý do quản trị viên phải ghi khi khóa, cấm đăng bài, đổi quyền hoặc kiểm duyệt.
// Một chỗ giữ giới hạn để các màn hình quản trị không bị lệch nhau.
public static class ModerationReason
{
    private const int MaxLength = 1000;

    public static bool IsValid([NotNullWhen(true)] string? reason)
    {
        return !string.IsNullOrWhiteSpace(reason) && reason.Length <= MaxLength;
    }
}
