using TechForum.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace TechForum.Api.Data.Repositories;

public sealed class ContentLimitRepository : IContentLimitRepository
{
    private readonly TechForumDbContext dbContext;

    public ContentLimitRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task<MemberStanding?> GetStandingAsync(string userId, CancellationToken cancellationToken)
    {
        return dbContext.Users.AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => new MemberStanding(user.CreatedAtUtc, user.Reputation))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<WindowCount> CountUploadsSinceAsync(
        string userId, DateTimeOffset since, bool videosOnly, CancellationToken cancellationToken)
    {
        var uploads = dbContext.MediaAssets.AsNoTracking()
            .Where(media => media.UploaderId == userId && media.CreatedAtUtc >= since);
        if (videosOnly)
        {
            uploads = uploads.Where(media => media.ContentType.StartsWith("video/"));
        }

        return await CountAsync(uploads.Select(media => media.CreatedAtUtc), cancellationToken);
    }

    public async Task<WindowCount> CountPublishedTopicsSinceAsync(
        string userId, DateTimeOffset since, CancellationToken cancellationToken)
    {
        // Bài chờ duyệt video chưa có ngày đăng nhưng đã được bấm đăng, nên tính theo ngày tạo.
        var published = dbContext.Topics.AsNoTracking()
            .Where(topic => topic.AuthorId == userId &&
                (topic.PublishedAtUtc >= since || (topic.Status == TopicStatus.AwaitingReview && topic.CreatedAtUtc >= since)))
            .Select(topic => topic.PublishedAtUtc ?? topic.CreatedAtUtc);
        return await CountAsync(published, cancellationToken);
    }

    private static async Task<WindowCount> CountAsync(IQueryable<DateTimeOffset> times, CancellationToken cancellationToken)
    {
        var count = await times.CountAsync(cancellationToken);
        if (count == 0) return new WindowCount(0, null);

        var oldest = await times.MinAsync(cancellationToken);
        return new WindowCount(count, oldest);
    }
}
