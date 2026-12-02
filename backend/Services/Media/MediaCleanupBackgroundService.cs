using TechForum.Api.Data;

namespace TechForum.Api.Services;

public sealed class MediaCleanupBackgroundService : DatabaseFriendlyJob
{
    private readonly IServiceScopeFactory scopeFactory;
    private readonly IConfiguration configuration;
    private readonly ILogger<MediaCleanupBackgroundService> logger;

    public MediaCleanupBackgroundService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        DatabaseActivity activity,
        TimeProvider timeProvider,
        ILogger<MediaCleanupBackgroundService> logger)
        : base(activity, timeProvider)
    {
        this.scopeFactory = scopeFactory;
        this.configuration = configuration;
        this.logger = logger;
    }

    // Chỉ chạy khi database đang thức sẵn (xem DatabaseFriendlyJob), để việc dọn dẹp không đánh thức Azure SQL.
    protected override TimeSpan Interval => TimeSpan.FromMinutes(Math.Max(1, configuration.GetValue<int?>("Media:CleanupIntervalMinutes") ?? 1440));

    protected override Task RunOnceAsync(CancellationToken cancellationToken) => CleanupAsync(cancellationToken);

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var storage = scope.ServiceProvider.GetRequiredService<IMediaStorageService>();
            var count = await storage.CleanupOrphansAsync(cancellationToken);
            if (count > 0)
            {
                logger.LogInformation("Đã dọn {Count} media chưa được gắn vào nội dung.", count);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Ứng dụng đang dừng.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không thể dọn media chưa được sử dụng.");
        }
    }
}
