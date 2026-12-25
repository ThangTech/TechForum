using Microsoft.AspNetCore.OutputCaching;

namespace TechForum.Api.Services;

// Bộ nhớ đệm cho các API công khai, chỉ với người chưa đăng nhập và bot (yêu cầu có token không bao giờ dùng hay tạo bản
// lưu). Khách đọc bài được trả từ bộ nhớ nên không đánh thức Azure SQL. Mọi thao tác ghi làm bộ nhớ đệm bị xóa ngay, nên
// bài mới, câu trả lời mới, điểm bình chọn hiện ngay; số liệu đổi theo thời gian (lượt xem...) chậm tối đa 10 phút.
public interface IPublicCache
{
    Task EvictAsync(CancellationToken cancellationToken);
}

public sealed class PublicCache : IPublicCache
{
    public const string PolicyName = "PublicRead";
    public const string Tag = "public";
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private readonly IOutputCacheStore store;

    public PublicCache(IOutputCacheStore store)
    {
        this.store = store;
    }

    public Task EvictAsync(CancellationToken cancellationToken)
    {
        return store.EvictByTagAsync(Tag, cancellationToken).AsTask();
    }
}

// Sau mỗi yêu cầu ghi thành công thì xóa bộ nhớ đệm, trừ những yêu cầu không đổi nội dung công khai.
public sealed class PublicCacheEvictionMiddleware
{
    // Đăng nhập, gia hạn phiên, bản nháp, thông báo, kiểm tra từ cấm, tải tệp (chưa gắn vào bài), hỏi trợ lý AI, lượt xem.
    private static readonly string[] IgnoredPrefixes =
    [
        "/api/auth", "/api/drafts", "/api/notifications", "/api/moderation/check", "/api/media", "/api/assistant"
    ];

    private readonly RequestDelegate next;

    public PublicCacheEvictionMiddleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(HttpContext context, IPublicCache cache)
    {
        await next(context);

        var request = context.Request;
        if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method)) return;
        if (context.Response.StatusCode >= 400) return;
        var path = request.Path.Value ?? string.Empty;
        if (!path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase)) return;
        if (IgnoredPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))) return;
        if (path.EndsWith("/view", StringComparison.OrdinalIgnoreCase)) return;

        await cache.EvictAsync(CancellationToken.None);
    }
}
