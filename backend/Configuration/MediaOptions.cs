namespace TechForum.Api.Configuration;

public sealed class MediaOptions
{
    public const string SectionName = "Media";

    public string StoragePath { get; init; } = "App_Data/uploads";
    public string RequestPath { get; init; } = "/media";
    public long MaxImageBytes { get; init; } = 5 * 1024 * 1024;
    public long MaxAvatarBytes { get; init; } = 2 * 1024 * 1024;
    // Đủ cho một đoạn quay màn hình ngắn để mô tả lỗi (GitHub cho 10 MB, Discord 20 MB với tài khoản miễn phí).
    public long MaxVideoBytes { get; init; } = 20 * 1024 * 1024;
    public int MaxVideoSeconds { get; init; } = 120;
    public int OrphanRetentionHours { get; init; } = 24;
    public int CleanupIntervalMinutes { get; init; } = 1440;
    public int CleanupBatchSize { get; init; } = 100;
}
