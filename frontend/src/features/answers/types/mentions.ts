export interface MentionCandidate {
  id: string
  displayName: string
  avatarUrl: string | null
}

// Đoạn "@..." đang gõ trong ô soạn.
export interface MentionTarget {
  keyword: string
  // Vị trí của chữ đang gõ trên màn hình, để đặt danh sách ngay dưới.
  getRect: () => DOMRect
  insert: (member: MentionCandidate) => void
}
