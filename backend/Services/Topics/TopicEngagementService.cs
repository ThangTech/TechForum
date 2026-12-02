using System.Security.Cryptography;
using System.Text;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public sealed class TopicEngagementService : ITopicEngagementService
{
    private readonly ITopicEngagementRepository repository;
    private readonly TopicViewBuffer viewBuffer;
    private readonly TimeProvider timeProvider;

    public TopicEngagementService(ITopicEngagementRepository repository, TopicViewBuffer viewBuffer, TimeProvider timeProvider)
    {
        this.repository = repository;
        this.viewBuffer = viewBuffer;
        this.timeProvider = timeProvider;
    }

    public void RecordView(Guid topicId, string visitorKey)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(visitorKey)));
        var now = timeProvider.GetUtcNow();
        viewBuffer.Add(new PendingTopicView(topicId, hash, DateOnly.FromDateTime(now.UtcDateTime), now));
    }

    public Task<TopicEngagementDto?> RecordShareAsync(Guid topicId, CancellationToken cancellationToken)
    {
        return repository.RecordShareAsync(topicId, cancellationToken);
    }
}
