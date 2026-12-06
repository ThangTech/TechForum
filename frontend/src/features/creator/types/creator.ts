// Số ngày gần nhất tính cả hôm nay (giờ Việt Nam).
export type CreatorRange = 7 | 30 | 90

export type CreatorTopicSort = 'newest' | 'views' | 'answers' | 'upvotes' | 'bookmarks'

export type CreatorMetricKey = 'viewCount' | 'upvoteCount' | 'bookmarkCount' | 'answerCount' | 'followerCount'

export type CreatorMetrics = Record<CreatorMetricKey, number>

export interface CreatorDay extends CreatorMetrics {
  date: string
}

export interface CreatorOverview {
  days: number
  startDate: string
  endDate: string
  timeZone: string
  topicCount: number
  // Tổng tới nay.
  totals: CreatorMetrics
  // Trong khoảng đã chọn và khoảng liền trước cùng độ dài.
  period: CreatorMetrics
  previousPeriod: CreatorMetrics
  series: CreatorDay[]
}

export interface CreatorTopic {
  id: string
  title: string
  type: 'Article' | 'Question'
  publishedAtUtc: string
  // Lượt đọc trong khoảng đã chọn; các số còn lại là tổng của bài.
  periodViewCount: number
  viewCount: number
  answerCount: number
  upvoteCount: number
  bookmarkCount: number
  // Bài mới đăng chưa hiện điểm, như ở trang bài.
  scoreHidden: boolean
}

export interface CreatorTopicPage {
  items: CreatorTopic[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}

export interface CreatorTopicFilters {
  days: CreatorRange
  sort: CreatorTopicSort
  page: number
  pageSize: number
}
