using Microsoft.EntityFrameworkCore;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;
using TechForum.Api.Services;

namespace TechForum.Api.Data.Repositories;

public sealed class TopicEngagementRepository : ITopicEngagementRepository
{
    private readonly TechForumDbContext dbContext;

    public TopicEngagementRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<int> RecordViewsAsync(IReadOnlyList<PendingTopicView> views, CancellationToken cancellationToken)
    {
        if (views.Count == 0) return 0;

        var topicIds = views.Select(view => view.TopicId).Distinct().ToArray();
        var publicIds = (await dbContext.Topics.AsNoTracking()
            .Where(TopicVisibility.IsPublic)
            .Where(topic => topicIds.Contains(topic.Id))
            .Select(topic => topic.Id)
            .ToListAsync(cancellationToken)).ToHashSet();

        var saved = 0;
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        foreach (var view in views.Where(view => publicIds.Contains(view.TopicId)))
        {
            // Mỗi người chỉ một lượt mỗi ngày; khóa giữ cho hai lần ghi cùng lúc không đếm trùng.
            var inserted = await dbContext.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO [TopicViews] ([TopicId], [VisitorKeyHash], [ViewedOnUtc], [FirstViewedAtUtc])
                SELECT {view.TopicId}, {view.VisitorKeyHash}, {view.ViewedOnUtc}, {view.FirstViewedAtUtc}
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM [TopicViews] WITH (UPDLOCK, HOLDLOCK)
                    WHERE [TopicId] = {view.TopicId}
                      AND [VisitorKeyHash] = {view.VisitorKeyHash}
                      AND [ViewedOnUtc] = {view.ViewedOnUtc}
                );
                """, cancellationToken);
            if (inserted == 0) continue;

            await dbContext.Topics
                .Where(item => item.Id == view.TopicId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(item => item.ViewCount, item => item.ViewCount + 1), cancellationToken);
            saved++;
        }
        await transaction.CommitAsync(cancellationToken);
        return saved;
    }

    public async Task<TopicEngagementDto?> RecordShareAsync(Guid topicId, CancellationToken cancellationToken)
    {
        var topic = await GetPublicTopicAsync(topicId, cancellationToken);
        if (topic is null)
        {
            return null;
        }
        await dbContext.Topics
            .Where(item => item.Id == topicId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.ShareCount, item => item.ShareCount + 1),
                cancellationToken);
        dbContext.Entry(topic).State = EntityState.Detached;
        var updated = await dbContext.Topics.AsNoTracking().SingleAsync(item => item.Id == topicId, cancellationToken);
        return new TopicEngagementDto(updated.ViewCount, updated.ShareCount);
    }

    private Task<Topic?> GetPublicTopicAsync(Guid topicId, CancellationToken cancellationToken)
    {
        return dbContext.Topics
            .Where(TopicVisibility.IsPublic)
            .SingleOrDefaultAsync(topic => topic.Id == topicId, cancellationToken);
    }
}
