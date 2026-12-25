using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Models;

namespace TechForum.Api.Tests.Fakes;

// Kho bài viết chỉ có một bài công khai.
public sealed class OneTopic(Topic topic) : ITopicRepository
{
    public Task<Topic?> GetAwaitingReviewForAuthorAsync(Guid id, string authorId, CancellationToken cancellationToken) =>
        Task.FromResult<Topic?>(null);

    public Task<Topic?> GetPublicByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult<Topic?>(id == topic.Id ? topic : null);
    public Task<TopicPage> GetPublicPageAsync(TopicQuery query, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<TopicPage> GetFollowingPageAsync(string followerId, TopicQuery query, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<TopicPage> GetOwnedPageAsync(string authorId, TopicQuery query, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<Topic?> GetOwnedByIdAsync(Guid id, string authorId, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<Category?> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<IReadOnlyList<Tag>> GetActiveTagsByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<bool> HasPublicAnswersAsync(Guid topicId, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<bool> TryAddAsync(Topic topic, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task SaveChangesAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
}
