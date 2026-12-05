using TechForum.Api.Data.Repositories;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Tests.Fakes;

// Kho media trong bộ nhớ, lọc giống các câu truy vấn của MediaAssetRepository.
public sealed class InMemoryMediaAssetRepository(params MediaAsset[] assets) : IMediaAssetRepository
{
    public List<MediaAsset> Items { get; } = [.. assets];

    public Task AddAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
    {
        Items.Add(mediaAsset);
        return Task.CompletedTask;
    }

    public Task<MediaAsset?> GetOwnedAsync(Guid id, string uploaderId, CancellationToken cancellationToken) =>
        Task.FromResult(Items.SingleOrDefault(item => item.Id == id && item.UploaderId == uploaderId));

    public Task<IReadOnlyList<MediaAsset>> GetOwnedUnattachedByIdsAsync(
        IReadOnlyCollection<Guid> ids, string uploaderId, CancellationToken cancellationToken) =>
        List(item => ids.Contains(item.Id) && item.UploaderId == uploaderId && item.TopicId == null && item.AnswerId == null);

    public Task<IReadOnlyList<MediaAsset>> GetOwnedAvailableForTopicByIdsAsync(
        IReadOnlyCollection<Guid> ids, string uploaderId, Guid topicId, CancellationToken cancellationToken) =>
        List(item => ids.Contains(item.Id) && item.UploaderId == uploaderId && item.AnswerId == null &&
            (item.TopicId == null || item.TopicId == topicId));

    public Task<IReadOnlyList<MediaAsset>> GetOwnedImagesForAnswerAsync(
        IReadOnlyCollection<string> urls, string uploaderId, Guid? answerId, CancellationToken cancellationToken) =>
        List(item => urls.Contains(item.PublicUrl, StringComparer.OrdinalIgnoreCase) && item.UploaderId == uploaderId &&
            item.TopicId == null && (item.AnswerId == null || item.AnswerId == answerId) &&
            item.ContentType.StartsWith("image/", StringComparison.Ordinal) && item.ReviewStatus == MediaReviewStatus.Approved);

    public Task<IReadOnlyList<MediaAsset>> GetAttachedToAnswerAsync(Guid answerId, CancellationToken cancellationToken) =>
        List(item => item.AnswerId == answerId);

    public Task<IReadOnlyList<MediaAsset>> GetOrphansOlderThanAsync(DateTimeOffset threshold, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MediaAsset>>(Items
            .Where(item => item.TopicId == null && item.AnswerId == null && item.CreatedAtUtc < threshold)
            .Take(take)
            .ToList());

    public Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
    {
        Items.Remove(mediaAsset);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<string>> GetPendingMediaUrlsAsync(Guid topicId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<string>>(Items
            .Where(item => item.TopicId == topicId && item.ReviewStatus == MediaReviewStatus.Pending)
            .Select(item => item.PublicUrl)
            .ToList());

    private Task<IReadOnlyList<MediaAsset>> List(Func<MediaAsset, bool> predicate) =>
        Task.FromResult<IReadOnlyList<MediaAsset>>(Items.Where(predicate).ToList());
}
