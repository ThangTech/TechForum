using Microsoft.EntityFrameworkCore;
using TechForum.Api.Dtos;

namespace TechForum.Api.Data.Repositories;

public sealed class MentionRepository : IMentionRepository
{
    // Cách so sánh không phân biệt hoa thường và dấu, để gõ "hoang" vẫn ra "Hoàng".
    private const string IgnoreAccents = "Latin1_General_100_CI_AI";

    private readonly TechForumDbContext dbContext;

    public MentionRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<MentionCandidateDto>> SearchAsync(
        Guid topicId,
        string viewerId,
        string keyword,
        int limit,
        CancellationToken cancellationToken)
    {
        var topicAuthorIds = dbContext.Topics
            .Where(TopicVisibility.IsPublic)
            .Where(topic => topic.Id == topicId)
            .Select(topic => topic.AuthorId);
        var answerAuthorIds = dbContext.Answers
            .Where(AnswerVisibility.IsPublic)
            .Where(answer => answer.TopicId == topicId)
            .Select(answer => answer.AuthorId);

        var members = dbContext.Users
            .AsNoTracking()
            .Where(user => user.Id != viewerId && user.EmailConfirmed)
            .Select(user => new
            {
                user.Id,
                user.DisplayName,
                user.AvatarUrl,
                IsInTopic = topicAuthorIds.Contains(user.Id) || answerAuthorIds.Contains(user.Id)
            });
        members = keyword.Length == 0
            ? members.Where(member => member.IsInTopic)
            : members.Where(member => EF.Functions.Collate(member.DisplayName, IgnoreAccents).Contains(keyword));

        return await members
            .OrderByDescending(member => member.IsInTopic)
            .ThenBy(member => member.DisplayName)
            .Take(limit)
            .Select(member => new MentionCandidateDto(member.Id, member.DisplayName, member.AvatarUrl))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetExistingUserIdsAsync(
        IReadOnlyCollection<string> userIds,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(user => userIds.Contains(user.Id))
            .Select(user => user.Id)
            .ToListAsync(cancellationToken);
    }
}
