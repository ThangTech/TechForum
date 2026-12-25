using TechForum.Api.Dtos;

namespace TechForum.Api.Services;

// Mô hình AI trả lời câu hỏi. Tách riêng để đổi sang dịch vụ khác (hoặc AI chạy trên máy mình) mà không sửa trợ lý.
public interface IAssistantModel
{
    bool IsConfigured { get; }

    // Trả Markdown; null khi AI không trả lời được lúc này (hết lượt, lỗi, quá thời gian).
    Task<string?> AskAsync(
        string instructions,
        IReadOnlyList<AssistantTurnDto> history,
        string question,
        CancellationToken cancellationToken);
}
