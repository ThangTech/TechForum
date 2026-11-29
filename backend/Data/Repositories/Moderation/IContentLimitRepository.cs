namespace TechForum.Api.Data.Repositories;

public interface IContentLimitRepository
{
    Task<MemberStanding?> GetStandingAsync(string userId, CancellationToken cancellationToken);

    // Tệp đã tải lên từ "since"; videosOnly thì chỉ đếm video.
    Task<WindowCount> CountUploadsSinceAsync(string userId, DateTimeOffset since, bool videosOnly, CancellationToken cancellationToken);

    // Bài đã xuất bản từ "since", kể cả bài đã xóa hoặc bị ẩn sau đó (xóa rồi đăng lại không lách được giới hạn).
    Task<WindowCount> CountPublishedTopicsSinceAsync(string userId, DateTimeOffset since, CancellationToken cancellationToken);
}

// Ngày tạo tài khoản và danh tiếng thật (có thể âm), đủ để biết có phải tài khoản mới.
public sealed record MemberStanding(DateTimeOffset CreatedAtUtc, int Reputation);

// Số mục trong khoảng thời gian và thời điểm của mục cũ nhất, để tính lúc nào có lại lượt.
public sealed record WindowCount(int Count, DateTimeOffset? OldestAtUtc);
