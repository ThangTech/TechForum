using TechForum.Api.Data;
using TechForum.Api.Data.Repositories;

namespace TechForum.Api.Services;

// Ghi các lượt xem đang chờ khi database đang thức sẵn. Database ngủ suốt 3 ngày, hoặc bộ nhớ đầy, thì mới tự đánh thức để
// ghi. Khi server dừng (deploy lại) thì ghi nốt.
public sealed class TopicViewFlushJob : DatabaseFriendlyJob
{
    private readonly TopicViewBuffer buffer;
    private readonly IServiceScopeFactory scopeFactory;
    private readonly ILogger<TopicViewFlushJob> logger;

    public TopicViewFlushJob(
        TopicViewBuffer buffer,
        IServiceScopeFactory scopeFactory,
        DatabaseActivity activity,
        TimeProvider timeProvider,
        ILogger<TopicViewFlushJob> logger)
        : base(activity, timeProvider)
    {
        this.buffer = buffer;
        this.scopeFactory = scopeFactory;
        this.logger = logger;
    }

    // Mỗi phút xem một lần; không có gì để ghi thì không chạm database.
    protected override TimeSpan Interval => TimeSpan.Zero;

    protected override TimeSpan MaxWait => TimeSpan.FromDays(3);

    protected override bool MustRunNow => buffer.Count >= TopicViewBuffer.MaxPending;

    protected override Task RunOnceAsync(CancellationToken cancellationToken) => FlushAsync(cancellationToken);

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await FlushAsync(cancellationToken);
    }

    public async Task FlushAsync(CancellationToken cancellationToken)
    {
        if (buffer.Count == 0) return;

        var views = buffer.TakeAll();
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<ITopicEngagementRepository>();
            var saved = await repository.RecordViewsAsync(views, cancellationToken);
            logger.LogInformation("Đã ghi {Saved}/{Total} lượt xem đang chờ.", saved, views.Count);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            buffer.Restore(views);
            logger.LogWarning(exception, "Chưa ghi được {Count} lượt xem; sẽ thử lại.", views.Count);
        }
    }
}
