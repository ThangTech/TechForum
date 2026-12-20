using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TechForum.Api.Hubs;

// Kênh báo tin từ server xuống trình duyệt. Server chỉ báo "có thay đổi", trình duyệt tự tải lại danh sách qua API,
// nên nội dung luôn đúng ngôn ngữ đang chọn và đúng số chưa đọc.
[Authorize]
public sealed class NotificationHub : Hub
{
    public const string Path = "/hubs/notifications";
    public const string ChangedEvent = "NotificationsChanged";
}
