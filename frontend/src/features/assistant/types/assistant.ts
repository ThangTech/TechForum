export interface AssistantReply {
  // Câu trả lời gốc (Markdown), gửi lại ở lượt sau để trợ lý nhớ cuộc trò chuyện.
  text: string
  // Bản đã được API làm sạch để hiển thị.
  html: string
}

export interface AssistantTurn {
  question: string
  reply: AssistantReply
}

export interface AssistantRequest {
  question: string
  isSummary: boolean
}
