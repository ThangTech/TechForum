using TechForum.Api.Data;

namespace TechForum.Api.Services;

// Việc nền chạy định kỳ nhưng "đi nhờ": chỉ chạy khi đã tới hạn và database đang thức sẵn vì người dùng. Database ngủ
// quá lâu (lâu hơn MaxWait) thì mới tự đánh thức để chạy, để việc dọn dẹp không bị dồn mãi. Kiểm tra mỗi phút chỉ đọc
// bộ nhớ, không chạm database.
public abstract class DatabaseFriendlyJob : BackgroundService
{
    private static readonly TimeSpan CheckEvery = TimeSpan.FromMinutes(1);

    private readonly DatabaseActivity activity;
    private readonly TimeProvider timeProvider;
    private DateTimeOffset? lastRunUtc;
    private DateTimeOffset startedUtc;

    protected DatabaseFriendlyJob(DatabaseActivity activity, TimeProvider timeProvider)
    {
        this.activity = activity;
        this.timeProvider = timeProvider;
        startedUtc = timeProvider.GetUtcNow();
    }

    // Tối thiểu bao lâu giữa hai lần chạy.
    protected abstract TimeSpan Interval { get; }

    // Quá lâu chưa chạy được (database ngủ suốt) thì chạy luôn dù phải đánh thức database.
    protected virtual TimeSpan MaxWait => TimeSpan.FromDays(7);

    // Phải chạy ngay dù database đang ngủ (ví dụ bộ nhớ chờ ghi đã đầy).
    protected virtual bool MustRunNow => false;

    protected abstract Task RunOnceAsync(CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(CheckEvery, timeProvider);
        do
        {
            if (ShouldRun(timeProvider.GetUtcNow()))
            {
                lastRunUtc = timeProvider.GetUtcNow();
                await RunOnceAsync(stoppingToken);
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    // Tách riêng để test được: tới hạn, và database đang thức hoặc đã chờ quá lâu.
    public bool ShouldRun(DateTimeOffset now)
    {
        var due = lastRunUtc is null || now - lastRunUtc.Value >= Interval;
        if (!due) return false;

        var waitedSince = lastRunUtc ?? startedUtc;
        return MustRunNow || activity.IsLikelyAwake() || now - waitedSince >= MaxWait;
    }
}
