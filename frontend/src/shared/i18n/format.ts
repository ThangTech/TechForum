import i18n from './i18n'
import { intlLocaleOf } from './languages'

// Ngày giờ và số theo ngôn ngữ đang chọn ("vi-VN" hoặc "en-US"). Tạo Intl lúc gọi, không giữ sẵn ở đầu file,
// để đổi ngôn ngữ là hiển thị đổi theo.
export const currentLocale = (): string => intlLocaleOf(i18n.language)

export const formatNumber = (value: number, options?: Intl.NumberFormatOptions): string =>
  new Intl.NumberFormat(currentLocale(), options).format(value)

export const formatDate = (value: string | number | Date, options: Intl.DateTimeFormatOptions): string =>
  new Intl.DateTimeFormat(currentLocale(), options).format(new Date(value))

// Ngày và giờ ngắn gọn, ví dụ "16:48 20 thg 12, 2026".
export const formatShortDateTime = (value: string): string =>
  formatDate(value, { dateStyle: 'medium', timeStyle: 'short' })

// Ngày và giờ đầy đủ, như Date.toLocaleString (dùng cho title khi rê chuột lên thời gian).
export const formatDateTime = (value: string | number | Date): string => new Date(value).toLocaleString(currentLocale())
