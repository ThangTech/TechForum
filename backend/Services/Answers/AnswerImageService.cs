using TechForum.Api.Data.Repositories;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

// Ảnh trong câu trả lời: chỉ dùng ảnh chính người viết tải lên và đã được quét xong (không có ảnh chờ duyệt).
// Tài khoản mới tối đa 5 ảnh như bài viết; mọi tài khoản tối đa 20 ảnh một câu trả lời.
public sealed class AnswerImageService : IAnswerImageService
{
    public const int MaxImagesPerAnswer = 20;
    private const string InvalidTitle = "Câu trả lời gửi lên chưa hợp lệ";

    private readonly IMediaAssetRepository mediaAssetRepository;
    private readonly IContentLimitService contentLimits;
    private readonly MediaUrlRules mediaUrlRules;

    public AnswerImageService(
        IMediaAssetRepository mediaAssetRepository,
        IContentLimitService contentLimits,
        MediaUrlRules mediaUrlRules)
    {
        this.mediaAssetRepository = mediaAssetRepository;
        this.contentLimits = contentLimits;
        this.mediaUrlRules = mediaUrlRules;
    }

    public async Task<Result<IReadOnlyList<MediaAsset>>> FindAsync(
        string authorId,
        string sanitizedBody,
        Guid? answerId,
        CancellationToken cancellationToken)
    {
        var urls = mediaUrlRules.FindTopicMediaUrls(sanitizedBody)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (urls.Length == 0)
        {
            return Result<IReadOnlyList<MediaAsset>>.Success([]);
        }

        if (urls.Length > MaxImagesPerAnswer)
        {
            return Invalid($"Một câu trả lời có tối đa {MaxImagesPerAnswer} ảnh. Hãy bớt ảnh hoặc viết thành một bài riêng.");
        }

        var limit = await contentLimits.CheckMediaPerAnswerAsync(authorId, urls.Length, cancellationToken);
        if (limit is not null)
        {
            return Invalid(limit);
        }

        // Ảnh của người khác, ảnh đã thuộc bài hay câu trả lời khác, video, hay ảnh còn chờ duyệt đều không khớp.
        var images = await mediaAssetRepository.GetOwnedImagesForAnswerAsync(urls, authorId, answerId, cancellationToken);
        if (images.Count != urls.Length)
        {
            return Invalid("Một số ảnh trong câu trả lời không còn dùng được (đã thuộc nội dung khác, đã bị xóa, " +
                "hoặc được sao chép từ chỗ khác). Hãy xóa chúng rồi tải ảnh lên lại.");
        }

        return Result<IReadOnlyList<MediaAsset>>.Success(images);
    }

    public async Task AttachAsync(Answer answer, IReadOnlyList<MediaAsset> images, bool isNew, CancellationToken cancellationToken)
    {
        if (!isNew)
        {
            // Ảnh bị xóa khỏi câu trả lời thành tệp mồ côi, việc dọn hằng ngày sẽ xóa sau.
            var attached = await mediaAssetRepository.GetAttachedToAnswerAsync(answer.Id, cancellationToken);
            foreach (var image in attached.Where(item => images.All(kept => kept.Id != item.Id)))
            {
                image.AnswerId = null;
            }
        }

        foreach (var image in images)
        {
            image.AnswerId = answer.Id;
            image.Answer = answer;
        }
    }

    private static Result<IReadOnlyList<MediaAsset>> Invalid(string message)
    {
        return Result<IReadOnlyList<MediaAsset>>.Fail(ErrorType.Validation, InvalidTitle, message, "bodyHtml");
    }
}
