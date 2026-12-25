using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

public interface ITopicAssistantService
{
    Task<Result<AssistantReplyDto>> AskAsync(
        Guid topicId,
        string userId,
        AskAssistantRequest request,
        CancellationToken cancellationToken);

    // Bản tóm tắt được giữ lại cho mọi người, nên chỉ người đầu tiên tốn một lượt gọi AI.
    Task<Result<AssistantReplyDto>> SummarizeAsync(
        Guid topicId,
        string userId,
        bool inEnglish,
        CancellationToken cancellationToken);
}
