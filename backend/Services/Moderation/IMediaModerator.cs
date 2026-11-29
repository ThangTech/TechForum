namespace TechForum.Api.Services;

// Máy kiểm duyệt ảnh và video (hiện là Gemini). Không bao giờ ném lỗi: không hỏi được thì trả Unavailable.
public interface IMediaModerator
{
    bool IsConfigured { get; }

    Task<MediaVerdict> CheckAsync(byte[] content, string mimeType, bool isVideo, CancellationToken cancellationToken);
}
