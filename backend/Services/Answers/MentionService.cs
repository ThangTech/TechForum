using TechForum.Api.Data.Repositories;
using TechForum.Api.Dtos;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

public sealed class MentionService : IMentionService
{
    private const int CandidateLimit = 6;
    // Chặn việc nhắc tên hàng loạt để làm phiền: quá số này thì những người sau không nhận thông báo.
    private const int MaxNotifiedPerAnswer = 10;

    private readonly IMentionRepository mentionRepository;
    private readonly INotificationService notificationService;

    public MentionService(IMentionRepository mentionRepository, INotificationService notificationService)
    {
        this.mentionRepository = mentionRepository;
        this.notificationService = notificationService;
    }

    public Task<IReadOnlyList<MentionCandidateDto>> SearchAsync(
        Guid topicId,
        string viewerId,
        string? keyword,
        CancellationToken cancellationToken)
    {
        return mentionRepository.SearchAsync(topicId, viewerId, keyword?.Trim() ?? string.Empty, CandidateLimit, cancellationToken);
    }

    public async Task NotifyAsync(
        Answer answer,
        string topicTitle,
        IReadOnlyCollection<string> skippedUserIds,
        CancellationToken cancellationToken)
    {
        var mentionedIds = MentionParser.FindUserIds(answer.BodyHtml)
            .Where(userId => userId != answer.AuthorId && !skippedUserIds.Contains(userId))
            .Take(MaxNotifiedPerAnswer)
            .ToList();
        if (mentionedIds.Count == 0)
        {
            return;
        }

        // HTML do trình duyệt gửi lên nên id trong đó có thể không có thật.
        var existingIds = await mentionRepository.GetExistingUserIdsAsync(mentionedIds, cancellationToken);
        foreach (var userId in existingIds)
        {
            await notificationService.AddMentionAsync(
                userId, answer.TopicId, answer.Id, answer.Author.DisplayName, topicTitle, cancellationToken);
        }
    }
}
