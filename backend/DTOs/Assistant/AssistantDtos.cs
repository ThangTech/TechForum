namespace TechForum.Api.Dtos;

// Một lượt hỏi và đáp đã xong. Trang web giữ cuộc trò chuyện và gửi lại; server không lưu.
public sealed record AssistantTurnDto(string Question, string Answer);

public sealed record AskAssistantRequest(string? Question, IReadOnlyList<AssistantTurnDto>? History = null);

// Text là câu trả lời gốc (Markdown) để gửi lại ở lượt sau; Html đã làm sạch để hiển thị.
public sealed record AssistantReplyDto(string Text, string Html);
