using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;

namespace TechForum.Api.Services;

// Hạn mức Gemini tính chung cho cả trang, nên giới hạn từng người (chống script) và giới hạn tổng của trang.
public sealed class AssistantRateLimiter : IDisposable
{
    private const string WholeSite = "site";

    private readonly PartitionedRateLimiter<string> perMinute;
    private readonly PartitionedRateLimiter<string> perDay;
    private readonly PartitionedRateLimiter<string> sitePerDay;

    public AssistantRateLimiter(IOptions<AssistantOptions> options)
    {
        var limits = options.Value;
        perMinute = MemberRateLimit.Create(limits.PerMinute, TimeSpan.FromMinutes(1));
        perDay = MemberRateLimit.Create(limits.PerDay, TimeSpan.FromDays(1));
        sitePerDay = MemberRateLimit.Create(limits.SitePerDay, TimeSpan.FromDays(1));
    }

    public bool TryAcquire(string userId, out TimeSpan retryAfter)
    {
        // Hỏi giới hạn hẹp trước, để người đã bị từ chối không làm tốn lượt chung của cả trang.
        return MemberRateLimit.TryAcquire(perMinute, userId, TimeSpan.FromSeconds(10), out retryAfter) &&
            MemberRateLimit.TryAcquire(perDay, userId, TimeSpan.FromHours(1), out retryAfter) &&
            MemberRateLimit.TryAcquire(sitePerDay, WholeSite, TimeSpan.FromHours(1), out retryAfter);
    }

    public void Dispose()
    {
        perMinute.Dispose();
        perDay.Dispose();
        sitePerDay.Dispose();
    }
}
