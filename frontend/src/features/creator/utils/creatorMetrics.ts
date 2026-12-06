import type { CreatorMetricKey, CreatorRange, CreatorTopicSort } from '../types/creator'

export interface CreatorMetricInfo {
  key: CreatorMetricKey
  label: string
  // Giải thích ngắn cách đếm, hiện dưới thẻ số liệu.
  hint: string
}

export const creatorMetrics: readonly CreatorMetricInfo[] = [
  { key: 'viewCount', label: 'Lượt đọc', hint: 'Mỗi người đọc một bài tính một lần mỗi ngày.' },
  { key: 'upvoteCount', label: 'Bình chọn tốt', hint: 'Trên bài và câu trả lời của bạn.' },
  { key: 'bookmarkCount', label: 'Lượt lưu', hint: 'Người khác lưu bài của bạn.' },
  { key: 'answerCount', label: 'Câu trả lời nhận được', hint: 'Câu trả lời và phản hồi của người khác trên bài của bạn.' },
  { key: 'followerCount', label: 'Người theo dõi mới', hint: 'Người bắt đầu theo dõi bạn.' },
]

export const creatorRanges: readonly CreatorRange[] = [7, 30, 90]

export const creatorSorts: readonly { value: CreatorTopicSort; label: string }[] = [
  { value: 'newest', label: 'Mới đăng' },
  { value: 'views', label: 'Đọc nhiều trong kỳ' },
  { value: 'upvotes', label: 'Nhiều bình chọn' },
  { value: 'bookmarks', label: 'Nhiều lượt lưu' },
  { value: 'answers', label: 'Nhiều câu trả lời' },
]

// Giá trị lạ trên địa chỉ thì về mặc định: 30 ngày, mới đăng, lượt đọc.
export const readCreatorRange = (value: string): CreatorRange =>
  creatorRanges.find((range) => String(range) === value) ?? 30

export const readCreatorSort = (value: string): CreatorTopicSort =>
  creatorSorts.find((sort) => sort.value === value)?.value ?? 'newest'

export const readCreatorMetric = (value: string): CreatorMetricKey =>
  creatorMetrics.find((metric) => metric.key === value)?.key ?? 'viewCount'

export type ChangeTone = 'up' | 'down' | 'same'

export interface MetricChange {
  tone: ChangeTone
  text: string
}

// So với khoảng liền trước. Kỳ trước bằng 0 thì không có phần trăm, chỉ ghi số tăng thêm.
export const describeChange = (current: number, previous: number): MetricChange => {
  if (current === previous) return { tone: 'same', text: 'Bằng kỳ trước' }
  const tone: ChangeTone = current > previous ? 'up' : 'down'
  if (previous === 0) return { tone, text: `+${current} so với kỳ trước` }
  const percent = Math.round(((current - previous) / previous) * 100)
  const shown = percent === 0 ? '<1' : String(Math.abs(percent))
  return { tone, text: `${tone === 'up' ? '+' : '−'}${shown}% so với kỳ trước` }
}

// "2026-12-07" -> "07/12"
export const shortDate = (date: string): string => date.slice(5).split('-').reverse().join('/')

// "2026-12-07" -> "07/12/2026"
export const fullDate = (date: string): string => date.split('-').reverse().join('/')
