export type RankingPeriod = 'day' | 'week' | 'month' | 'all'

export interface RankedTopic {
  rank: number
  id: string
  title: string
  type: 'Article' | 'Question'
  category: { id: string; name: string; slug: string }
  author: { id: string; displayName: string }
  // Độ hot trong khoảng thời gian đã chọn; viewCount, answerCount cũng chỉ tính trong khoảng đó.
  heat: number
  viewCount: number
  answerCount: number
}

export interface RankedAuthor {
  rank: number
  id: string
  displayName: string
  avatarUrl: string | null
  bio: string | null
  heat: number
  reputation: number
  followerCount: number
}

export interface Ranking<T> {
  period: RankingPeriod
  generatedAtUtc: string
  items: T[]
}
