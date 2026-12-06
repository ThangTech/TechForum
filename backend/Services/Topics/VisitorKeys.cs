using System.Security.Cryptography;
using System.Text;

namespace TechForum.Api.Services;

// Khóa người đọc của bảng TopicViews: thành viên theo mã tài khoản, khách theo cookie. Chỉ lưu bản băm SHA-256.
// Ghi lượt đọc và gợi ý tác giả (đọc lại lịch sử của thành viên) phải dùng cùng cách này.
public static class VisitorKeys
{
    public static string ForUser(string userId) => $"user:{userId}";

    public static string ForGuest(string cookieValue) => $"guest:{cookieValue}";

    public static string Hash(string visitorKey) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(visitorKey)));
}
