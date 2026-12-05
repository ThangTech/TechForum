using TechForum.Api.Services;

namespace TechForum.Api.Tests.Fakes;

// Mặc định cho qua mọi thứ, dùng cho test không liên quan tới giới hạn theo ngày. Đặt câu từ chối để thử nhánh hết lượt.
public sealed class FakeContentLimitService : IContentLimitService
{
    public LimitRefusal? UploadRefusal { get; set; }
    public LimitRefusal? PublishRefusal { get; set; }
    public string? MediaPerTopicRefusal { get; set; }
    public string? MediaPerAnswerRefusal { get; set; }

    public Task<LimitRefusal?> CheckUploadAsync(string userId, bool isVideo, CancellationToken cancellationToken) =>
        Task.FromResult(UploadRefusal);

    public Task<LimitRefusal?> CheckPublishAsync(string userId, CancellationToken cancellationToken) =>
        Task.FromResult(PublishRefusal);

    public Task<string?> CheckMediaPerTopicAsync(string userId, int mediaCount, CancellationToken cancellationToken) =>
        Task.FromResult(MediaPerTopicRefusal);

    public Task<string?> CheckMediaPerAnswerAsync(string userId, int imageCount, CancellationToken cancellationToken) =>
        Task.FromResult(MediaPerAnswerRefusal);
}
