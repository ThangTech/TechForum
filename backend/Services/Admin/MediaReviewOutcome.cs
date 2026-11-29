namespace TechForum.Api.Services;

// Kết quả của một lần duyệt video, quyết định câu báo cho người đăng.
public enum MediaReviewOutcome
{
    // Video thêm vào bài đã đăng: giờ mọi người xem được.
    VideoShown,
    // Video cuối cùng của bài chờ duyệt đã được duyệt: bài lên cho mọi người.
    TopicPublished,
    // Video bị gỡ khỏi bài đã đăng; phần còn lại của bài giữ nguyên.
    VideoRemoved,
    // Video bị gỡ khỏi bài chờ duyệt: bài về bản nháp để tác giả sửa rồi đăng lại.
    TopicBackToDraft
}
