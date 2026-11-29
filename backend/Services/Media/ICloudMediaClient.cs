namespace TechForum.Api.Services;

public class CloudMediaException(string message, Exception? innerException = null)
    : Exception(message, innerException);

// Cloudinary nhận được yêu cầu nhưng từ chối tệp (quá lớn, quá nhiều điểm ảnh, tệp hỏng): báo được cho thành viên.
public sealed class CloudMediaRejectedException(string cloudMessage)
    : CloudMediaException($"Cloudinary từ chối tệp: {cloudMessage}.")
{
    public string CloudMessage { get; } = cloudMessage;
}

// Địa chỉ của tệp vừa tải lên; video thì có thêm thời lượng (giây) do Cloudinary đọc từ tệp. Moderated: ảnh đã được
// add-on AI của Cloudinary quét và cho qua (false khi chưa bật add-on hoặc add-on hết lượt).
public sealed record CloudUpload(string Url, double? DurationSeconds = null, bool Moderated = false);

// Class duy nhất nói chuyện với Cloudinary, để phần kiểm tra tệp (kích thước, loại, chủ sở hữu)
// viết một lần và test được mà không cần mạng.
public interface ICloudMediaClient
{
    bool IsConfigured { get; }

    Task<CloudUpload> UploadAsync(
        Stream content,
        string fileName,
        CloudResourceType resourceType,
        string publicId,
        CancellationToken cancellationToken);

    // Tệp đã không còn thì không tính là lỗi.
    Task DeleteAsync(CloudAsset asset, CancellationToken cancellationToken);

    // Bản nhẹ (tối đa 360p, chất lượng thấp, vẫn có tiếng) của một video, Cloudinary tạo sẵn ngay sau khi nhận video,
    // để gửi cho máy kiểm duyệt mà không tốn băng thông của bản đầy đủ.
    string CreateReviewCopyUrl(CloudAsset video);
}
