namespace TechForum.Api.Services;

// Video cần máy quét. Bài được đăng thì cho video vào đây; tác vụ chạy ngầm lấy ra quét từng cái một.
public interface IMediaReviewQueue
{
    void Enqueue(Guid mediaId);

    // Thử lại sau một lúc (bản nhẹ để quét chưa tạo xong, Gemini tạm lỗi).
    void EnqueueLater(Guid mediaId, TimeSpan delay);

    IAsyncEnumerable<Guid> ReadAllAsync(CancellationToken cancellationToken);
}
