import { currentLocale, formatNumber } from '../i18n/format'
import i18n from '../i18n/i18n'

// Số gọn cho các dòng thống kê nhỏ: 950, 8,6k, 1,2tr (tiếng Anh: 8.6K, 1.2M). Dấu thập phân theo ngôn ngữ đang chọn.
export const formatCompactCount = (value: number): string => {
  const shorten = (amount: number, unit: string) => {
    const rounded = amount >= 100 ? Math.round(amount) : Math.round(amount * 10) / 10
    return `${formatNumber(rounded, { useGrouping: false })}${unit}`
  }
  if (value < 1000) return String(Math.max(0, value))
  if (value < 1_000_000) return shorten(value / 1000, i18n.t('common:compact.thousand'))
  return shorten(value / 1_000_000, i18n.t('common:compact.million'))
}

const timeUnits: { unit: Intl.RelativeTimeFormatUnit; seconds: number }[] = [
  { unit: 'year', seconds: 365 * 24 * 3600 },
  { unit: 'month', seconds: 30 * 24 * 3600 },
  { unit: 'week', seconds: 7 * 24 * 3600 },
  { unit: 'day', seconds: 24 * 3600 },
  { unit: 'hour', seconds: 3600 },
  { unit: 'minute', seconds: 60 },
]

// Thời gian tương đối: "3 năm trước", "5 phút trước" (tiếng Anh: "3 years ago"); dưới một phút là "vừa xong".
export const formatTimeAgo = (value: string, now: Date = new Date()): string => {
  const seconds = Math.max(0, (now.getTime() - new Date(value).getTime()) / 1000)
  const relativeTime = new Intl.RelativeTimeFormat(currentLocale(), { numeric: 'always' })
  for (const { unit, seconds: size } of timeUnits) {
    if (seconds >= size) return relativeTime.format(-Math.floor(seconds / size), unit)
  }
  return i18n.t('common:time.justNow')
}
