namespace TechForum.Api.Services;

public interface IContentLimitService
{
    // Null khi còn lượt. Kiểm tra trước khi gửi tệp lên Cloudinary để không tốn băng thông vô ích.
    Task<LimitRefusal?> CheckUploadAsync(string userId, bool isVideo, CancellationToken cancellationToken);

    // Null khi được xuất bản thêm bài. Chỉ tài khoản mới bị giới hạn số bài mỗi ngày.
    Task<LimitRefusal?> CheckPublishAsync(string userId, CancellationToken cancellationToken);

    // Null khi số ảnh, video trong một bài được phép. Chỉ tài khoản mới bị giới hạn.
    Task<string?> CheckMediaPerTopicAsync(string userId, int mediaCount, CancellationToken cancellationToken);

    // Như trên, cho số ảnh trong một câu trả lời (dùng cùng giới hạn với bài).
    Task<string?> CheckMediaPerAnswerAsync(string userId, int imageCount, CancellationToken cancellationToken);
}

// Bị từ chối vì hết lượt: câu báo cho thành viên và số giây tới khi có lại lượt (header Retry-After).
public sealed record LimitRefusal(string Title, string Message, int RetryAfterSeconds);
