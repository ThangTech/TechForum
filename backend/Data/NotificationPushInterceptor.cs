using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TechForum.Api.Hubs;
using TechForum.Api.Models;

namespace TechForum.Api.Data;

// Thông báo được tạo ở nhiều nơi (trả lời, bình chọn, kiểm duyệt, báo cáo...). Đặt ở đây thì mọi thông báo đã lưu
// đều được đẩy xuống trình duyệt của người nhận, không nơi nào phải nhớ gọi SignalR.
public sealed class NotificationPushInterceptor : SaveChangesInterceptor
{
    private readonly IHubContext<NotificationHub> hubContext;
    private List<string> recipientIds = [];

    public NotificationPushInterceptor(IHubContext<NotificationHub> hubContext)
    {
        this.hubContext = hubContext;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        // Phải ghi nhớ trước khi lưu: lưu xong thì EF không còn biết dòng nào vừa thay đổi.
        recipientIds = eventData.Context!.ChangeTracker.Entries<Notification>()
            .Where(entry => entry.State == EntityState.Added || entry.State == EntityState.Modified)
            .Select(entry => entry.Entity.UserId)
            .Distinct()
            .ToList();
        return ValueTask.FromResult(result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        if (recipientIds.Count > 0)
        {
            await hubContext.Clients.Users(recipientIds).SendAsync(NotificationHub.ChangedEvent, CancellationToken.None);
        }
        return result;
    }
}
