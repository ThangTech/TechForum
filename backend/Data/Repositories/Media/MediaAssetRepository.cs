using TechForum.Api.Enums;
using Microsoft.EntityFrameworkCore;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed class MediaAssetRepository : IMediaAssetRepository
{
    private readonly TechForumDbContext dbContext;

    public MediaAssetRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task AddAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
    {
        dbContext.MediaAssets.Add(mediaAsset);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<MediaAsset?> GetOwnedAsync(
        Guid id,
        string uploaderId,
        CancellationToken cancellationToken)
    {
        return dbContext.MediaAssets.SingleOrDefaultAsync(
            item => item.Id == id && item.UploaderId == uploaderId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<MediaAsset>> GetOwnedUnattachedByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        string uploaderId,
        CancellationToken cancellationToken)
    {
        return await dbContext.MediaAssets
            .Where(item =>
                ids.Contains(item.Id) &&
                item.UploaderId == uploaderId &&
                item.TopicId == null &&
                item.AnswerId == null)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MediaAsset>> GetOwnedAvailableForTopicByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        string uploaderId,
        Guid topicId,
        CancellationToken cancellationToken)
    {
        return await dbContext.MediaAssets
            .Where(item =>
                ids.Contains(item.Id) &&
                item.UploaderId == uploaderId &&
                item.AnswerId == null &&
                (item.TopicId == null || item.TopicId == topicId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MediaAsset>> GetOwnedImagesForAnswerAsync(
        IReadOnlyCollection<string> urls,
        string uploaderId,
        Guid? answerId,
        CancellationToken cancellationToken)
    {
        return await dbContext.MediaAssets
            .Where(item =>
                urls.Contains(item.PublicUrl) &&
                item.UploaderId == uploaderId &&
                item.TopicId == null &&
                (item.AnswerId == null || item.AnswerId == answerId) &&
                item.ContentType.StartsWith("image/") &&
                item.ReviewStatus == MediaReviewStatus.Approved)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MediaAsset>> GetAttachedToAnswerAsync(Guid answerId, CancellationToken cancellationToken)
    {
        return await dbContext.MediaAssets
            .Where(item => item.AnswerId == answerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetPendingMediaUrlsAsync(Guid topicId, CancellationToken cancellationToken)
    {
        return await dbContext.MediaAssets.AsNoTracking()
            .Where(item => item.TopicId == topicId && item.ReviewStatus == MediaReviewStatus.Pending)
            .Select(item => item.PublicUrl)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MediaAsset>> GetOrphansOlderThanAsync(
        DateTimeOffset threshold,
        int take,
        CancellationToken cancellationToken)
    {
        return await dbContext.MediaAssets
            // Ảnh bản nháp còn dùng thì không phải tệp mồ côi: thành viên có thể quay lại bản nháp.
            .Where(item => item.TopicId == null && item.AnswerId == null && item.CreatedAtUtc < threshold &&
                !dbContext.Drafts.Any(draft => draft.MediaIds.Contains(item.Id)))
            .OrderBy(item => item.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
    {
        dbContext.MediaAssets.Remove(mediaAsset);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
