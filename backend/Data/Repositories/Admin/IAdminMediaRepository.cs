using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public interface IAdminMediaRepository
{
    // Video chờ duyệt đã gắn vào một bài, cũ nhất trước (đăng trước thì được duyệt trước).
    Task<AdminMediaPage> GetPendingPageAsync(int page, int pageSize, CancellationToken cancellationToken);

    // Kèm bài chứa video, để gỡ video khỏi nội dung khi bị từ chối.
    Task<MediaAsset?> GetPendingAsync(Guid id, CancellationToken cancellationToken);

    // Bài còn video nào khác chờ duyệt không (bài chỉ lên khi mọi video đều được duyệt).
    Task<bool> HasOtherPendingAsync(Guid topicId, Guid mediaId, CancellationToken cancellationToken);

    // Video chờ duyệt của bài đã bấm đăng mà máy chưa quét xong (chưa có ghi chú, còn lượt thử).
    Task<IReadOnlyList<Guid>> GetUncheckedPendingIdsAsync(int maxAttempts, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken);
}

public sealed record AdminMediaPage(IReadOnlyList<MediaAsset> Items, int TotalItems);
