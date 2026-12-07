import { currentLocale } from '../../../shared/i18n/format'
import i18n from '../../../shared/i18n/i18n'
import type { CreatorMetricKey, CreatorRange, CreatorTopicSort } from '../types/creator'

export interface CreatorMetricInfo {
  key: CreatorMetricKey
  label: string
  // Giải thích ngắn cách đếm, hiện dưới thẻ số liệu.
  hint: string
}

export const creatorMetricKeys: readonly CreatorMetricKey[] = ['viewCount', 'upvoteCount', 'bookmarkCount', 'answerCount', 'followerCount']

// Tên và cách đếm theo ngôn ngữ đang chọn (từ điển creator, metrics.*); gọi lúc vẽ để đổi ngôn ngữ là đổi theo.
export const getCreatorMetrics = (): CreatorMetricInfo[] => creatorMetricKeys.map((key) => ({
  key,
  label: i18n.t(`creator:metrics.${key}.label`),
  hint: i18n.t(`creator:metrics.${key}.hint`),
}))

export const creatorRanges: readonly CreatorRange[] = [7, 30, 90]

// Tên cách sắp xếp nằm trong từ điển creator (sorts.*).
export const creatorSorts: readonly CreatorTopicSort[] = ['newest', 'views', 'upvotes', 'bookmarks', 'answers']

// Giá trị lạ trên địa chỉ thì về mặc định: 30 ngày, mới đăng, lượt đọc.
export const readCreatorRange = (value: string): CreatorRange =>
  creatorRanges.find((range) => String(range) === value) ?? 30

export const readCreatorSort = (value: string): CreatorTopicSort =>
  creatorSorts.find((sort) => sort === value) ?? 'newest'

export const readCreatorMetric = (value: string): CreatorMetricKey =>
  creatorMetricKeys.find((key) => key === value) ?? 'viewCount'

export type ChangeTone = 'up' | 'down' | 'same'

export interface MetricChange {
  tone: ChangeTone
  text: string
}

// So với khoảng liền trước. Kỳ trước bằng 0 thì không có phần trăm, chỉ ghi số tăng thêm.
export const describeChange = (current: number, previous: number): MetricChange => {
  if (current === previous) return { tone: 'same', text: i18n.t('creator:change.same') }
  const tone: ChangeTone = current > previous ? 'up' : 'down'
  if (previous === 0) return { tone, text: i18n.t('creator:change.added', { count: current }) }
  const percent = Math.round(((current - previous) / previous) * 100)
  const shown = percent === 0 ? '<1' : String(Math.abs(percent))
  return { tone, text: i18n.t('creator:change.percent', { sign: tone === 'up' ? '+' : '−', value: shown }) }
}

// Ngày, tháng (và năm) theo thứ tự của ngôn ngữ đang chọn, luôn ngăn bằng "/". Đọc theo UTC để không lệch ngày.
const numericDate = (date: string, withYear: boolean): string =>
  new Intl.DateTimeFormat(currentLocale(), { day: '2-digit', month: '2-digit', year: withYear ? 'numeric' : undefined, timeZone: 'UTC' })
    .formatToParts(new Date(`${date}T00:00:00Z`))
    .filter((part) => part.type !== 'literal')
    .map((part) => part.value)
    .join('/')

// "2026-12-07" -> "07/12" (tiếng Anh: "12/07").
export const shortDate = (date: string): string => numericDate(date, false)

// "2026-12-07" -> "07/12/2026" (tiếng Anh: "12/07/2026").
export const fullDate = (date: string): string => numericDate(date, true)
