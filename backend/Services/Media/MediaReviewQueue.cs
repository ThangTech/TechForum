using System.Threading.Channels;

namespace TechForum.Api.Services;

// Nằm trong bộ nhớ nên mất khi server khởi động lại; tác vụ chạy ngầm quét lại DB một lần lúc khởi động để nhặt lại.
// Không đọc DB theo chu kỳ, vì như thế Azure SQL gói miễn phí không bao giờ được ngủ và tiêu hết hạn mức vCore.
public sealed class MediaReviewQueue : IMediaReviewQueue
{
    private readonly Channel<Guid> channel = Channel.CreateUnbounded<Guid>(new UnboundedChannelOptions { SingleReader = true });

    public void Enqueue(Guid mediaId)
    {
        channel.Writer.TryWrite(mediaId);
    }

    public void EnqueueLater(Guid mediaId, TimeSpan delay)
    {
        _ = Task.Delay(delay).ContinueWith(_ => channel.Writer.TryWrite(mediaId), TaskScheduler.Default);
    }

    public IAsyncEnumerable<Guid> ReadAllAsync(CancellationToken cancellationToken)
    {
        return channel.Reader.ReadAllAsync(cancellationToken);
    }
}
