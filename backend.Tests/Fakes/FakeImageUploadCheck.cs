using Microsoft.AspNetCore.Http;
using TechForum.Api.Services;

namespace TechForum.Api.Tests.Fakes;

// Mặc định nhận mọi ảnh. Đặt Result để thử nhánh ảnh bị từ chối hoặc phải chờ duyệt.
public sealed class FakeImageUploadCheck : IImageUploadCheck
{
    public ImageCheckResult Result { get; set; } = ImageCheckResult.Accepted;
    public int Calls { get; private set; }
    public bool? LastCanWaitForReview { get; private set; }

    public Task<ImageCheckResult> CheckAsync(CloudUpload upload, IFormFile file, string contentType, bool canWaitForReview,
        CancellationToken cancellationToken)
    {
        Calls++;
        LastCanWaitForReview = canWaitForReview;
        return Task.FromResult(Result);
    }
}
