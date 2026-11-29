using Microsoft.AspNetCore.Http;
using TechForum.Api.Services;

namespace TechForum.Api.Tests.Fakes;

// Mặc định nhận mọi ảnh. Đặt Refusal để thử nhánh ảnh bị máy quét dự phòng từ chối.
public sealed class FakeImageUploadCheck : IImageUploadCheck
{
    public ImageCheckRefusal? Refusal { get; set; }
    public int Calls { get; private set; }

    public Task<ImageCheckRefusal?> CheckAsync(CloudUpload upload, IFormFile file, string contentType, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(Refusal);
    }
}
