using TechForum.Api.Services;

namespace TechForum.Api.Tests.Fakes;

// Thay cho Cloudinary trong test, không đi qua mạng. Địa chỉ trả về có dạng giống Cloudinary để kiểm tra được quy tắc của site.
public sealed class FakeCloudMediaClient : ICloudMediaClient
{
    public bool IsConfigured { get; set; } = true;

    // (id trên Cloudinary, loại, tên tệp) của mỗi lần tải lên.
    public List<(string PublicId, CloudResourceType Type, string FileName)> Uploads { get; } = [];

    public List<CloudAsset> Deleted { get; } = [];

    // Giả lập Cloudinary không kết nối được.
    public bool Fails { get; set; }

    // Giả lập Cloudinary từ chối chính tệp (kết nối vẫn tốt).
    public string? RejectWith { get; set; }

    // Trả địa chỉ này thay cho địa chỉ đúng.
    public string? AddressToReturn { get; set; }

    public HashSet<string> UndeletableIds { get; } = [];

    // Thời lượng (giây) Cloudinary báo cho video tải lên.
    public double? VideoSeconds { get; set; }

    // Ảnh đã được add-on AI của Cloudinary quét (false: chưa bật hoặc hết lượt).
    public bool ImagesModerated { get; set; }

    public string CreateReviewCopyUrl(CloudAsset video) =>
        $"https://res.cloudinary.com/{TestMediaRules.CloudName}/video/upload/c_limit,h_360,q_auto:low,w_640/{video.PublicId}.mp4";

    public Task<CloudUpload> UploadAsync(
        Stream content,
        string fileName,
        CloudResourceType resourceType,
        string publicId,
        CancellationToken cancellationToken)
    {
        if (Fails)
        {
            throw new CloudMediaException("Cloudinary không phản hồi.");
        }

        if (RejectWith is not null)
        {
            throw new CloudMediaRejectedException(RejectWith);
        }

        // Đọc hết các byte như client thật làm khi gửi tệp.
        using var buffer = new MemoryStream();
        content.CopyTo(buffer);

        Uploads.Add((publicId, resourceType, fileName));
        var extension = Path.GetExtension(fileName);
        var kind = resourceType == CloudResourceType.Video ? "video" : "image";
        var url = AddressToReturn ??
            $"https://res.cloudinary.com/{TestMediaRules.CloudName}/{kind}/upload/v1699999999/{publicId}{extension}";
        return Task.FromResult(new CloudUpload(url, resourceType == CloudResourceType.Video ? VideoSeconds : null,
            resourceType == CloudResourceType.Image && ImagesModerated));
    }

    public Task DeleteAsync(CloudAsset asset, CancellationToken cancellationToken)
    {
        if (Fails || UndeletableIds.Contains(asset.PublicId))
        {
            throw new CloudMediaException("Cloudinary không phản hồi.");
        }

        Deleted.Add(asset);
        return Task.CompletedTask;
    }
}
