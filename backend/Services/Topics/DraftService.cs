using System.Net;
using System.Text.RegularExpressions;
using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Enums;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

public sealed partial class DraftService : IDraftService
{
    private const int MaxTitleLength = 200;
    private const int MaxSummaryLength = 500;
    private const int MaxBodyLength = 100_000;
    private const int MaxTagCount = 5;
    private const int MaxMediaCount = 20;

    private readonly IDraftRepository draftRepository;
    private readonly IMediaAssetRepository mediaAssetRepository;
    private readonly IContentSanitizer contentSanitizer;
    private readonly MediaUrlRules mediaUrlRules;
    private readonly TimeProvider timeProvider;

    public DraftService(
        IDraftRepository draftRepository,
        IMediaAssetRepository mediaAssetRepository,
        IContentSanitizer contentSanitizer,
        MediaUrlRules mediaUrlRules,
        TimeProvider timeProvider)
    {
        this.draftRepository = draftRepository;
        this.mediaAssetRepository = mediaAssetRepository;
        this.contentSanitizer = contentSanitizer;
        this.mediaUrlRules = mediaUrlRules;
        this.timeProvider = timeProvider;
    }

    public async Task<DraftDto?> GetAsync(string userId, Guid? topicId, CancellationToken cancellationToken)
    {
        var draft = await draftRepository.GetForTargetAsync(userId, topicId, cancellationToken);
        if (draft is null)
        {
            return null;
        }

        var media = await GetUsableMediaAsync(userId, topicId, draft.MediaIds, cancellationToken);
        return Map(draft, media);
    }

    public async Task<Result<DraftDto>> SaveAsync(
        string userId,
        SaveDraftRequest request,
        CancellationToken cancellationToken)
    {
        var title = request.Title?.Trim() ?? string.Empty;
        if (title.Length > MaxTitleLength)
        {
            return Invalid("title", $"Tiêu đề không được vượt quá {MaxTitleLength} ký tự.");
        }

        var summary = request.Summary?.Trim() ?? string.Empty;
        if (summary.Length > MaxSummaryLength)
        {
            return Invalid("summary", $"Tóm tắt không được vượt quá {MaxSummaryLength} ký tự.");
        }

        var type = TopicType.Article;
        if (!string.IsNullOrWhiteSpace(request.Type) && !TryParseType(request.Type, out type))
        {
            return Invalid("type", "Loại nội dung phải là 'article' hoặc 'question'.");
        }

        var rawBody = request.BodyHtml ?? string.Empty;
        if (rawBody.Length > MaxBodyLength)
        {
            return Invalid("bodyHtml", $"Nội dung không được vượt quá {MaxBodyLength:N0} ký tự.");
        }

        // Làm sạch giống bài viết để bản nháp không bao giờ chứa HTML mà bài viết không được chứa.
        var body = contentSanitizer.Sanitize(rawBody).Trim();
        if (title.Length == 0 && summary.Length == 0 && !HasContent(body))
        {
            return Invalid("bodyHtml", "Chưa có nội dung nào để lưu bản nháp.");
        }

        var tagIds = (request.TagIds ?? []).Distinct().ToList();
        if (tagIds.Count > MaxTagCount || tagIds.Any(tagId => tagId == Guid.Empty))
        {
            return Invalid("tagIds", $"Chỉ được chọn tối đa {MaxTagCount} thẻ hợp lệ.");
        }

        var requestedMediaIds = (request.MediaIds ?? []).Distinct().ToList();
        if (requestedMediaIds.Count > MaxMediaCount || requestedMediaIds.Any(mediaId => mediaId == Guid.Empty))
        {
            return Invalid("mediaIds", $"Chỉ được dùng tối đa {MaxMediaCount} media hợp lệ trong một nội dung.");
        }

        // Bản nháp của bài đang sửa chỉ thuộc về bài của chính thành viên đó.
        if (request.TopicId.HasValue &&
            !await draftRepository.OwnsTopicAsync(userId, request.TopicId.Value, cancellationToken))
        {
            return Result<DraftDto>.Fail(ErrorType.NotFound, "Không tìm thấy nội dung", "Nội dung không tồn tại hoặc không thuộc tài khoản này.");
        }

        // Chỉ giữ tệp của thành viên còn trống (hoặc đã ở trong bài này); tệp khác bị bỏ qua không báo lỗi,
        // vì bản nháp vẫn phải lưu được dù một tệp vừa bị xóa.
        var media = await GetUsableMediaAsync(userId, request.TopicId, requestedMediaIds, cancellationToken);

        var existing = await draftRepository.GetForTargetAsync(userId, request.TopicId, cancellationToken);
        var draft = existing ?? NewDraft(userId, request.TopicId, title, summary, body);
        Fill(draft, title, summary, body, type, request.CategoryId, tagIds, media);

        if (existing is null && !await draftRepository.TryAddAsync(draft, cancellationToken))
        {
            // Yêu cầu khác vừa tạo bản nháp đầu tiên của đích này: thay bản đó.
            draft = await draftRepository.GetForTargetAsync(userId, request.TopicId, cancellationToken)
                ?? throw new InvalidOperationException("The draft that blocked the insert was not found.");
            Fill(draft, title, summary, body, type, request.CategoryId, tagIds, media);
            await draftRepository.SaveChangesAsync(cancellationToken);
        }
        else if (existing is not null)
        {
            await draftRepository.SaveChangesAsync(cancellationToken);
        }

        return Result<DraftDto>.Success(Map(draft, media));
    }

    private static Draft NewDraft(string userId, Guid? topicId, string title, string summary, string body)
    {
        return new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TopicId = topicId,
            Title = title,
            Summary = summary,
            BodyHtml = body
        };
    }

    private void Fill(
        Draft draft,
        string title,
        string summary,
        string body,
        TopicType type,
        Guid? categoryId,
        List<Guid> tagIds,
        IReadOnlyList<MediaAsset> media)
    {
        draft.Title = title;
        draft.Summary = summary;
        draft.BodyHtml = body;
        draft.Type = type;
        draft.CategoryId = categoryId == Guid.Empty ? null : categoryId;
        draft.TagIds = tagIds;
        draft.MediaIds = media.Select(item => item.Id).ToList();
        draft.UpdatedAtUtc = timeProvider.GetUtcNow();
    }

    public Task DeleteAsync(string userId, Guid? topicId, CancellationToken cancellationToken)
    {
        return draftRepository.DeleteForTargetAsync(userId, topicId, cancellationToken);
    }

    private async Task<IReadOnlyList<MediaAsset>> GetUsableMediaAsync(
        string userId,
        Guid? topicId,
        IReadOnlyCollection<Guid> mediaIds,
        CancellationToken cancellationToken)
    {
        if (mediaIds.Count == 0)
        {
            return [];
        }

        return topicId.HasValue
            ? await mediaAssetRepository.GetOwnedAvailableForTopicByIdsAsync(mediaIds, userId, topicId.Value, cancellationToken)
            : await mediaAssetRepository.GetOwnedUnattachedByIdsAsync(mediaIds, userId, cancellationToken);
    }

    // Ảnh, video trong bản nháp mà không còn dùng được (đã gắn vào bài khác, ví dụ bài vừa đăng từ chính bản nháp này,
    // hoặc đã bị xóa) bị bỏ khỏi nội dung. Nếu để lại, nội dung có tệp mà danh sách tệp thì không, và bài không lưu được.
    private DraftDto Map(Draft draft, IReadOnlyList<MediaAsset> media)
    {
        var usable = media.Select(item => item.PublicUrl).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unusable = mediaUrlRules.FindTopicMediaUrls(draft.BodyHtml)
            .Where(url => !usable.Contains(url))
            .Distinct(StringComparer.OrdinalIgnoreCase);
        return new(
            draft.Id,
            draft.TopicId,
            draft.Title,
            draft.Summary,
            PendingMediaHtml.Hide(draft.BodyHtml, unusable),
            draft.Type == TopicType.Question ? "question" : "article",
            draft.CategoryId,
            draft.TagIds,
            media.Select(item => new TopicMediaDto(item.Id, item.PublicUrl, item.ContentType)).ToList(),
            draft.UpdatedAtUtc);
    }

    private static Result<DraftDto> Invalid(string field, string message)
    {
        return Result<DraftDto>.Fail(ErrorType.Validation, "Bản nháp chưa hợp lệ", message, field);
    }

    // Thẻ trống mà trình soạn thảo để lại (<p><br></p>) không tính là nội dung.
    private static bool HasContent(string html)
    {
        var text = WebUtility.HtmlDecode(HtmlTags().Replace(html, string.Empty)).Trim();
        return text.Length > 0 || MediaTags().IsMatch(html);
    }

    private static bool TryParseType(string? value, out TopicType type)
    {
        if (string.Equals(value?.Trim(), "question", StringComparison.OrdinalIgnoreCase))
        {
            type = TopicType.Question;
            return true;
        }

        type = TopicType.Article;
        return string.Equals(value?.Trim(), "article", StringComparison.OrdinalIgnoreCase);
    }

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex HtmlTags();

    [GeneratedRegex(@"<(img|video)\b", RegexOptions.IgnoreCase)]
    private static partial Regex MediaTags();
}
