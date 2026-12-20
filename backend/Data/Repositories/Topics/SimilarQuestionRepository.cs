using Microsoft.EntityFrameworkCore;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;

namespace TechForum.Api.Data.Repositories;

public sealed class SimilarQuestionRepository : ISimilarQuestionRepository
{
    private readonly TechForumDbContext dbContext;

    public SimilarQuestionRepository(TechForumDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SimilarQuestionDto>> GetCandidatesAsync(
        IReadOnlyList<string> words,
        int limit,
        CancellationToken cancellationToken)
    {
        return await dbContext.Topics
            .AsNoTracking()
            .Where(topic => topic.Type == TopicType.Question)
            .Where(TopicVisibility.IsPublic)
            .Where(topic => words.Any(word => topic.SearchText.Contains(word)))
            .OrderByDescending(topic => words.Count(word => topic.SearchText.Contains(word)))
            .ThenByDescending(topic => topic.PublishedAtUtc)
            .Take(limit)
            .Select(topic => new SimilarQuestionDto(
                topic.Id,
                topic.Title,
                topic.Answers.AsQueryable().Count(AnswerVisibility.IsPublic),
                topic.AcceptedAnswerId != null))
            .ToListAsync(cancellationToken);
    }
}
