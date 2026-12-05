import type { TopicAuthor, TopicCategory, TopicType } from './topics'

export interface RelatedTopic {
  id: string
  title: string
  summary: string
  type: TopicType
  category: TopicCategory
  author: TopicAuthor
  publishedAtUtc: string
  sharedTagCount: number
  isSameCategory: boolean
  viewCount: number
  // 0 khi điểm đang được ẩn (vài giờ đầu sau khi đăng).
  score: number
  scoreHidden: boolean
}
