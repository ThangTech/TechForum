using TechForum.Api.Models;

namespace TechForum.Api.Services;

public interface IAnswerImageService
{
    // Tìm các ảnh trong nội dung câu trả lời. Lỗi khi vượt giới hạn hoặc có ảnh không thuộc người viết.
    // answerId: câu trả lời đang sửa (được giữ ảnh nó đã có); null khi viết mới.
    Task<Result<IReadOnlyList<MediaAsset>>> FindAsync(
        string authorId,
        string sanitizedBody,
        Guid? answerId,
        CancellationToken cancellationToken);

    // Gắn ảnh vào câu trả lời và tách các ảnh đã bị xóa khỏi nội dung. Chưa lưu: lưu cùng câu trả lời.
    Task AttachAsync(Answer answer, IReadOnlyList<MediaAsset> images, bool isNew, CancellationToken cancellationToken);
}
