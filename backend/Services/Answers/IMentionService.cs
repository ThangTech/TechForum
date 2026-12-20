using TechForum.Api.Dtos;
using TechForum.Api.Models;

namespace TechForum.Api.Services;

public interface IMentionService
{
    // Những người hiện ra khi thành viên gõ @ trong ô trả lời.
    Task<IReadOnlyList<MentionCandidateDto>> SearchAsync(
        Guid topicId,
        string viewerId,
        string? keyword,
        CancellationToken cancellationToken);

    // Báo cho những người được nhắc tên trong câu trả lời, trừ tác giả và những người trong skippedUserIds.
    Task NotifyAsync(
        Answer answer,
        string topicTitle,
        IReadOnlyCollection<string> skippedUserIds,
        CancellationToken cancellationToken);
}
