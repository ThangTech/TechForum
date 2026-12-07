export const appLanguages = ['vi', 'en'] as const

export type AppLanguage = (typeof appLanguages)[number]

// Tên ngôn ngữ viết bằng chính ngôn ngữ đó, nên không dịch.
export const languageNames: Record<AppLanguage, string> = { vi: 'Tiếng Việt', en: 'English' }

// Locale cho Intl (ngày giờ, số) của từng ngôn ngữ.
const intlLocales: Record<AppLanguage, string> = { vi: 'vi-VN', en: 'en-US' }

// Mọi giá trị lạ (chưa chọn, mã vùng như "en-GB") quy về một trong hai ngôn ngữ; mặc định là tiếng Việt.
export const toAppLanguage = (value: string | null | undefined): AppLanguage =>
  value?.toLowerCase().startsWith('en') ? 'en' : 'vi'

export const intlLocaleOf = (language: string | null | undefined): string => intlLocales[toAppLanguage(language)]
