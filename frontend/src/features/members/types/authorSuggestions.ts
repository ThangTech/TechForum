// Một tác giả được gợi ý theo dõi. reason: vì sao gợi ý ("Bạn đã đọc 3 bài của họ", "Viết về #React"...).
export interface AuthorSuggestion {
  id: string
  displayName: string
  avatarUrl: string | null
  bio: string | null
  reputation: number
  followerCount: number
  reason: string
}
