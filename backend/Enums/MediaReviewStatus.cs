namespace TechForum.Api.Enums;

// Số được lưu trong DB nên không được đổi. Tệp cũ (trước khi có duyệt video) mặc định là Approved.
public enum MediaReviewStatus
{
    // Người khác xem được. Ảnh luôn ở trạng thái này vì được quét ngay khi tải lên.
    Approved = 0,
    // Video mới: chỉ người đăng thấy, chờ máy quét hoặc quản trị viên duyệt.
    Pending = 1
}
