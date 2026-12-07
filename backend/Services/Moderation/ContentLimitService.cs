using Microsoft.Extensions.Options;
using TechForum.Api.Configuration;
using TechForum.Api.Data.Repositories;

namespace TechForum.Api.Services;

// Giới hạn theo 24 giờ gần nhất: số tệp tải lên cho mọi tài khoản, số bài và số ảnh trong một bài cho tài khoản mới.
public sealed class ContentLimitService : IContentLimitService
{
    private static readonly TimeSpan Window = TimeSpan.FromHours(24);

    private readonly IContentLimitRepository repository;
    private readonly IOptions<ContentLimitOptions> options;
    private readonly TimeProvider timeProvider;

    public ContentLimitService(IContentLimitRepository repository, IOptions<ContentLimitOptions> options, TimeProvider timeProvider)
    {
        this.repository = repository;
        this.options = options;
        this.timeProvider = timeProvider;
    }

    public async Task<LimitRefusal?> CheckUploadAsync(string userId, bool isVideo, CancellationToken cancellationToken)
    {
        var limits = options.Value;
        var isNew = await IsNewMemberAsync(userId, cancellationToken);
        var since = timeProvider.GetUtcNow() - Window;

        if (isVideo)
        {
            var videoLimit = isNew ? limits.NewMemberVideosPerDay : limits.VideosPerDay;
            var videos = await repository.CountUploadsSinceAsync(userId, since, videosOnly: true, cancellationToken);
            if (videos.Count >= videoLimit)
            {
                return Refuse("Bạn đã tải đủ số video trong ngày", $"{videoLimit} video", isNew, "tải tiếp", videos);
            }
        }

        var uploadLimit = isNew ? limits.NewMemberUploadsPerDay : limits.UploadsPerDay;
        var uploads = await repository.CountUploadsSinceAsync(userId, since, videosOnly: false, cancellationToken);
        return uploads.Count >= uploadLimit
            ? Refuse("Bạn đã tải đủ số tệp trong ngày", $"{uploadLimit} ảnh và video", isNew, "tải tiếp", uploads)
            : null;
    }

    public async Task<LimitRefusal?> CheckPublishAsync(string userId, CancellationToken cancellationToken)
    {
        if (!await IsNewMemberAsync(userId, cancellationToken)) return null;

        var limit = options.Value.NewMemberTopicsPerDay;
        var published = await repository.CountPublishedTopicsSinceAsync(userId, timeProvider.GetUtcNow() - Window, cancellationToken);
        return published.Count >= limit
            ? Refuse("Bạn đã đăng đủ số bài trong ngày", $"{limit} bài", isNew: true, "đăng tiếp", published)
            : null;
    }

    public Task<string?> CheckMediaPerTopicAsync(string userId, int mediaCount, CancellationToken cancellationToken)
    {
        return CheckMediaCountAsync(userId, mediaCount, "ảnh hoặc video trong một bài", cancellationToken);
    }

    public Task<string?> CheckMediaPerAnswerAsync(string userId, int imageCount, CancellationToken cancellationToken)
    {
        return CheckMediaCountAsync(userId, imageCount, "ảnh trong một câu trả lời", cancellationToken);
    }

    private async Task<string?> CheckMediaCountAsync(string userId, int count, string what, CancellationToken cancellationToken)
    {
        var limits = options.Value;
        // Ít hơn giới hạn thì không cần hỏi DB.
        if (count <= limits.NewMemberMediaPerTopic || !await IsNewMemberAsync(userId, cancellationToken)) return null;

        return $"Tài khoản mới được chèn tối đa {limits.NewMemberMediaPerTopic} {what}. {LiftHint(limits)}";
    }

    private async Task<bool> IsNewMemberAsync(string userId, CancellationToken cancellationToken)
    {
        var standing = await repository.GetStandingAsync(userId, cancellationToken);
        if (standing is null) return true;

        var limits = options.Value;
        var age = timeProvider.GetUtcNow() - standing.CreatedAtUtc;
        return age < TimeSpan.FromDays(limits.NewMemberDays) && standing.Reputation < limits.NewMemberReputation;
    }

    // "Tài khoản mới được ... tối đa 3 video trong 24 giờ. Bạn có thể tải tiếp sau khoảng 5 giờ. ..."
    private LimitRefusal Refuse(string title, string allowance, bool isNew, string action, WindowCount count)
    {
        var now = timeProvider.GetUtcNow();
        var freeAt = (count.OldestAtUtc ?? now) + Window;
        var seconds = MemberRateLimit.ToSeconds(freeAt - now);
        var who = isNew ? "Tài khoản mới được" : "Mỗi tài khoản được";
        // Cả câu viết liền một chuỗi để bảng dịch tiếng Anh (EnglishCatalog) khớp được trọn câu.
        var hint = isNew ? " " + LiftHint(options.Value) : string.Empty;
        var message = $"{who} tối đa {allowance} trong 24 giờ. Bạn có thể {action} sau khoảng {MemberRateLimit.FormatWait(seconds)}.{hint}";
        return new LimitRefusal(title, message, seconds);
    }

    private static string LiftHint(ContentLimitOptions limits)
    {
        return $"Giới hạn được nới khi tài khoản đủ {limits.NewMemberDays} ngày hoặc có {limits.NewMemberReputation} điểm danh tiếng.";
    }
}
