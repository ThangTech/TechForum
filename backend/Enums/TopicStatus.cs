namespace TechForum.Api.Enums;

// Lưu trong DB dưới dạng chữ ("Draft"...), nên đổi tên là phải đổi dữ liệu.
public enum TopicStatus
{
    Draft = 1,
    Published = 2,
    // Tác giả đã bấm đăng nhưng bài có video chưa duyệt: chỉ tác giả thấy, bài lên khi mọi video được duyệt
    // (giống YouTube, TikTok, Reddit giữ bài video lại cho tới khi xử lý xong).
    AwaitingReview = 3
}
