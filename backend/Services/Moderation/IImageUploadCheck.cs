namespace TechForum.Api.Services;

public interface IImageUploadCheck
{
    // Null khi ảnh được nhận. Ngược lại là câu báo cho thành viên và ảnh phải bị xóa khỏi Cloudinary.
    Task<ImageCheckRefusal?> CheckAsync(CloudUpload upload, IFormFile file, string contentType, CancellationToken cancellationToken);
}

// IsUnavailable: không kiểm tra được lúc này (503, thử lại sau); false là ảnh không phù hợp (400).
public sealed record ImageCheckRefusal(string Message, bool IsUnavailable);
