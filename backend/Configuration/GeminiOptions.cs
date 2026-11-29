namespace TechForum.Api.Configuration;

// Kiểm duyệt ảnh, video bằng Gemini. ApiKey là bí mật: đặt bằng biến môi trường (Gemini__ApiKey), không ghi vào file
// được commit. Để trống thì không dùng Gemini: ảnh chỉ qua Cloudinary, video chờ quản trị viên duyệt.
public sealed class GeminiOptions
{
    public const string SectionName = "Gemini";

    public string ApiKey { get; init; } = string.Empty;

    // "latest" luôn trỏ tới bản lite mới nhất, để model cũ bị Google ngừng thì trang vẫn chạy. Bản lite nhanh và có
    // hạn mức miễn phí cao, đủ cho việc phân loại ảnh và video ngắn.
    public string Model { get; init; } = "gemini-flash-lite-latest";
    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta";

    // Ảnh được chờ ngay lúc tải lên nên phải nhanh; video chạy ngầm nên chờ được lâu hơn.
    public int ImageTimeoutSeconds { get; init; } = 25;
    public int VideoTimeoutSeconds { get; init; } = 120;

    // Gửi kèm trực tiếp trong yêu cầu thì tổng phải dưới 20 MB, mà base64 làm tệp to thêm 1/3.
    public long MaxInlineBytes { get; init; } = 14 * 1024 * 1024;

    // Video: thử lại khi bản quét chưa tạo xong hoặc Gemini tạm lỗi, tối đa ngần ấy lần, mỗi lần cách nhau ngần ấy giây.
    public int VideoMaxAttempts { get; init; } = 4;
    public int VideoRetryDelaySeconds { get; init; } = 90;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
}
