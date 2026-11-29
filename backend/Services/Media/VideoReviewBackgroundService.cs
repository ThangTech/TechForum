using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data.Repositories;

namespace TechForum.Api.Services;

// Lấy từng video trong hàng đợi ra cho máy quét. Lúc khởi động hỏi DB một lần để nhặt video chưa quét xong (hàng đợi
// nằm trong bộ nhớ nên mất khi server khởi động lại); sau đó chỉ làm việc khi có bài mới được đăng.
public sealed class VideoReviewBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory scopeFactory;
    private readonly IMediaReviewQueue queue;
    private readonly IOptions<GeminiOptions> options;
    private readonly ILogger<VideoReviewBackgroundService> logger;

    public VideoReviewBackgroundService(
        IServiceScopeFactory scopeFactory,
        IMediaReviewQueue queue,
        IOptions<GeminiOptions> options,
        ILogger<VideoReviewBackgroundService> logger)
    {
        this.scopeFactory = scopeFactory;
        this.queue = queue;
        this.options = options;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.IsConfigured)
        {
            logger.LogInformation("Chưa cấu hình Gemini: video mới chờ quản trị viên duyệt.");
            return;
        }

        await PickUpUncheckedAsync(stoppingToken);
        var retryDelay = TimeSpan.FromSeconds(Math.Max(10, options.Value.VideoRetryDelaySeconds));
        await foreach (var mediaId in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var reviewer = scope.ServiceProvider.GetRequiredService<AutoMediaReviewer>();
                if (await reviewer.ReviewAsync(mediaId, stoppingToken) == AutoReviewStep.RetryLater)
                {
                    queue.EnqueueLater(mediaId, retryDelay);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // Một video lỗi không làm dừng các video khác; nó vẫn chờ quản trị viên duyệt.
                logger.LogError(exception, "Lỗi khi máy quét video {MediaId}.", mediaId);
            }
        }
    }

    private async Task PickUpUncheckedAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IAdminMediaRepository>();
            foreach (var mediaId in await repository.GetUncheckedPendingIdsAsync(options.Value.VideoMaxAttempts, stoppingToken))
            {
                queue.Enqueue(mediaId);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // DB chưa sẵn sàng lúc khởi động (Azure SQL đang thức dậy): video vẫn chờ quản trị viên, lần khởi động sau nhặt lại.
            logger.LogWarning(exception, "Không đọc được danh sách video chờ quét lúc khởi động.");
        }
    }
}
