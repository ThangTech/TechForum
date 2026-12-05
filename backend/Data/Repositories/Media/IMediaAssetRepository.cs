using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public interface IMediaAssetRepository
{
    Task AddAsync(MediaAsset mediaAsset, CancellationToken cancellationToken);

    Task<MediaAsset?> GetOwnedAsync(
        Guid id,
        string uploaderId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MediaAsset>> GetOwnedUnattachedByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        string uploaderId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MediaAsset>> GetOwnedAvailableForTopicByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        string uploaderId,
        Guid topicId,
        CancellationToken cancellationToken);

    // Ảnh đã duyệt của thành viên, tìm theo địa chỉ, chưa gắn vào đâu hoặc đã thuộc chính câu trả lời này.
    Task<IReadOnlyList<MediaAsset>> GetOwnedImagesForAnswerAsync(
        IReadOnlyCollection<string> urls,
        string uploaderId,
        Guid? answerId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<MediaAsset>> GetAttachedToAnswerAsync(Guid answerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MediaAsset>> GetOrphansOlderThanAsync(
        DateTimeOffset threshold,
        int take,
        CancellationToken cancellationToken);

    Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken);

    // Địa chỉ các ảnh, video của bài còn chờ duyệt.
    Task<IReadOnlyList<string>> GetPendingMediaUrlsAsync(Guid topicId, CancellationToken cancellationToken);
}
