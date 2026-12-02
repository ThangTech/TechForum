using TechForum.Api.Data;

namespace TechForum.Api.Services;

// Mỗi ngày một lần, lúc database đang thức sẵn, để bảng RefreshTokens không lớn mãi.
public sealed class RefreshTokenCleanupBackgroundService : DatabaseFriendlyJob
{
    private readonly IServiceScopeFactory scopeFactory;
    private readonly IConfiguration configuration;
    private readonly ILogger<RefreshTokenCleanupBackgroundService> logger;

    public RefreshTokenCleanupBackgroundService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        DatabaseActivity activity,
        TimeProvider timeProvider,
        ILogger<RefreshTokenCleanupBackgroundService> logger)
        : base(activity, timeProvider)
    {
        this.scopeFactory = scopeFactory;
        this.configuration = configuration;
        this.logger = logger;
    }

    // Chỉ chạy khi database đang thức sẵn (xem DatabaseFriendlyJob), để việc dọn dẹp không đánh thức Azure SQL.
    protected override TimeSpan Interval => TimeSpan.FromHours(Math.Max(1, configuration.GetValue<int?>("RefreshTokens:CleanupIntervalHours") ?? 24));

    protected override Task RunOnceAsync(CancellationToken cancellationToken) => CleanupAsync(cancellationToken);

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var cleanupService = scope.ServiceProvider.GetRequiredService<IRefreshTokenCleanupService>();
            var count = await cleanupService.DeleteExpiredAsync(cancellationToken);
            if (count > 0)
            {
                logger.LogInformation("Đã xóa {Count} refresh token đã hết hạn.", count);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Ứng dụng đang dừng.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không thể dọn refresh token đã hết hạn.");
        }
    }
}
