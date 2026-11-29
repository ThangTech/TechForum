using TechForum.Api.Services;

namespace TechForum.Api.Tests.Fakes;

public sealed class FakeMediaReviewQueue : IMediaReviewQueue
{
    public List<Guid> Queued { get; } = [];
    public List<(Guid Id, TimeSpan Delay)> Later { get; } = [];

    public void Enqueue(Guid mediaId) => Queued.Add(mediaId);

    public void EnqueueLater(Guid mediaId, TimeSpan delay) => Later.Add((mediaId, delay));

    public IAsyncEnumerable<Guid> ReadAllAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
}
