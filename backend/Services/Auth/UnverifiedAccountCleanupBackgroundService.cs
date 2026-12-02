using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data;
using TechForum.Api.Data.Repositories;

namespace TechForum.Api.Services;

// Mỗi ngày một lần, lúc database đang thức sẵn: xóa tài khoản không xác minh email sau EmailVerification:UnverifiedAccountDays ngày,
// để người đã đăng ký trước bằng email của người khác không giữ email đó mãi.
public sealed class UnverifiedAccountCleanupBackgroundService : DatabaseFriendlyJob
{
    private const int BatchSize = 100;

    private readonly IServiceScopeFactory scopeFactory;
    private readonly IOptions<EmailVerificationOptions> options;
    private readonly TimeProvider timeProvider;
    private readonly ILogger<UnverifiedAccountCleanupBackgroundService> logger;

    public UnverifiedAccountCleanupBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<EmailVerificationOptions> options,
        TimeProvider timeProvider,
        DatabaseActivity activity,
        ILogger<UnverifiedAccountCleanupBackgroundService> logger)
        : base(activity, timeProvider)
    {
        this.scopeFactory = scopeFactory;
        this.options = options;
        this.timeProvider = timeProvider;
        this.logger = logger;
    }

    // Chỉ chạy khi database đang thức sẵn (xem DatabaseFriendlyJob), để việc dọn dẹp không đánh thức Azure SQL.
    protected override TimeSpan Interval => TimeSpan.FromDays(1);

    protected override Task RunOnceAsync(CancellationToken cancellationToken) => CleanupAsync(cancellationToken);

    public async Task<int> CleanupAsync(CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IUnverifiedAccountRepository>();
            var days = Math.Max(1, options.Value.UnverifiedAccountDays);
            var expired = await repository.GetExpiredAsync(timeProvider.GetUtcNow().AddDays(-days), BatchSize, cancellationToken);
            foreach (var userId in expired)
            {
                await repository.DeleteAsync(userId, cancellationToken);
            }
            if (expired.Count > 0)
            {
                logger.LogInformation("Đã xóa {Count} tài khoản không xác minh email sau {Days} ngày.", expired.Count, days);
            }
            return expired.Count;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return 0;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Không dọn được tài khoản chưa xác minh email.");
            return 0;
        }
    }
}
