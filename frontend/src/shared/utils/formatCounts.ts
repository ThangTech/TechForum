// Số gọn cho các dòng thống kê nhỏ: 950, 8,6k, 1,2tr. Dùng dấu phẩy thập phân như cách viết số tiếng Việt.
export const formatCompactCount = (value: number): string => {
  const shorten = (amount: number, unit: string) => {
    const rounded = amount >= 100 ? Math.round(amount) : Math.round(amount * 10) / 10
    return `${String(rounded).replace('.', ',')}${unit}`
  }
  if (value < 1000) return String(Math.max(0, value))
  if (value < 1_000_000) return shorten(value / 1000, 'k')
  return shorten(value / 1_000_000, 'tr')
}

const timeUnits: { unit: Intl.RelativeTimeFormatUnit; seconds: number }[] = [
  { unit: 'year', seconds: 365 * 24 * 3600 },
  { unit: 'month', seconds: 30 * 24 * 3600 },
  { unit: 'week', seconds: 7 * 24 * 3600 },
  { unit: 'day', seconds: 24 * 3600 },
  { unit: 'hour', seconds: 3600 },
  { unit: 'minute', seconds: 60 },
]

const relativeTime = new Intl.RelativeTimeFormat('vi', { numeric: 'always' })

// Thời gian tương đối: "3 năm trước", "5 phút trước"; dưới một phút là "vừa xong".
export const formatTimeAgo = (value: string, now: Date = new Date()): string => {
  const seconds = Math.max(0, (now.getTime() - new Date(value).getTime()) / 1000)
  for (const { unit, seconds: size } of timeUnits) {
    if (seconds >= size) return relativeTime.format(-Math.floor(seconds / size), unit)
  }
  return 'vừa xong'
}
