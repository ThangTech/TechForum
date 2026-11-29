using Microsoft.EntityFrameworkCore;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Data.Repositories;

public sealed class AdminMediaRepository : IAdminMediaRepository
{
    private readonly TechForumDbContext dbContext;

    public AdminMediaRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<AdminMediaPage> GetPendingPageAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var pending = dbContext.MediaAssets.AsNoTracking()
            .Where(item => item.ReviewStatus == MediaReviewStatus.Pending && item.TopicId != null);
        var total = await pending.CountAsync(cancellationToken);
        var items = await pending
            .OrderBy(item => item.CreatedAtUtc)
            .ThenBy(item => item.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(item => item.Uploader)
            .Include(item => item.Topic)
            .ToListAsync(cancellationToken);
        return new AdminMediaPage(items, total);
    }

    public Task<MediaAsset?> GetPendingAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.MediaAssets
            .Include(item => item.Topic)
            .SingleOrDefaultAsync(item => item.Id == id && item.ReviewStatus == MediaReviewStatus.Pending && item.TopicId != null,
                cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(MediaAsset mediaAsset, CancellationToken cancellationToken)
    {
        dbContext.MediaAssets.Remove(mediaAsset);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
