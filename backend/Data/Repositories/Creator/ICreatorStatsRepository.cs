using TechForum.Api.Enums;

namespace TechForum.Api.Data.Repositories;

// Chỉ đếm trên nội dung đang công khai của tác giả; hoạt động của chính tác giả (tự lưu, tự trả lời) không tính.
public interface ICreatorStatsRepository
{
    Task<CreatorTotalsData> GetTotalsAsync(string authorId, CancellationToken cancellationToken);

    // Hoạt động trong [startUtc, endUtcExclusive), nhóm theo ngày Việt Nam.
    Task<IReadOnlyList<CreatorDayData>> GetDailyActivityAsync(
        string authorId,
        DateTimeOffset startUtc,
        DateTimeOffset endUtcExclusive,
        CancellationToken cancellationToken);

    // Bình chọn của bài đăng sau scoreVisibleBeforeUtc (điểm còn ẩn) tính là 0, kể cả khi sắp xếp.
    Task<CreatorTopicPage> GetTopicPageAsync(
        string authorId,
        DateTimeOffset periodStartUtc,
        DateTimeOffset scoreVisibleBeforeUtc,
        CreatorTopicSort sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
}
