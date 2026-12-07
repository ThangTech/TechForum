import i18n from 'i18next'
import { initReactI18next } from 'react-i18next'
import { appLanguages, toAppLanguage, type AppLanguage } from './languages'
import { resources } from './resources'

export const LANGUAGE_STORAGE_KEY = 'techforum-language'

// Ngôn ngữ người dùng đã chọn lần trước. Chưa chọn, hoặc trình duyệt chặn bộ nhớ (cửa sổ ẩn danh), thì là tiếng Việt:
// không theo ngôn ngữ trình duyệt vì nhiều người Việt dùng trình duyệt tiếng Anh mà vẫn muốn đọc diễn đàn tiếng Việt.
export const readStoredLanguage = (storage: Pick<Storage, 'getItem'> | null): AppLanguage => {
  try {
    return toAppLanguage(storage?.getItem(LANGUAGE_STORAGE_KEY))
  } catch {
    return 'vi'
  }
}

const browserStorage = (): Storage | null => {
  try {
    return typeof window === 'undefined' ? null : window.localStorage
  } catch {
    return null
  }
}

// Môi trường không có trang thật (test chạy trong Node) thì bỏ qua.
const hasPage = () => typeof document !== 'undefined' && Boolean(document.documentElement)

// Tiêu đề chung đặt lần gần nhất. Tab còn hiện đúng chuỗi này nghĩa là trang hiện tại không đặt tiêu đề riêng.
let generalTitle: string | null = null

// Tiêu đề và mô tả chung của trang web theo ngôn ngữ đang chọn (trang không có usePageMeta, hoặc vừa rời trang đó).
export const showGeneralPageMeta = () => {
  if (!hasPage()) return
  generalTitle = i18n.t('layout:meta.title')
  document.title = generalTitle
  document.querySelector<HTMLMetaElement>('meta[name="description"]')?.setAttribute('content', i18n.t('layout:meta.description'))
}

const showLanguageOnPage = (language: string) => {
  if (!hasPage()) return
  document.documentElement.lang = toAppLanguage(language)
  // Tiêu đề riêng (vd tên bài) để usePageMeta tự lo; chỉ đổi khi đang hiện tiêu đề chung.
  if (document.title === generalTitle) showGeneralPageMeta()
}

i18n.on('languageChanged', showLanguageOnPage)

void i18n.use(initReactI18next).init({
  resources,
  lng: readStoredLanguage(browserStorage()),
  supportedLngs: [...appLanguages],
  fallbackLng: 'vi',
  defaultNS: 'common',
  ns: Object.keys(resources.vi),
  // Từ điển nằm sẵn trong bundle nên khởi tạo xong ngay, không cần Suspense.
  initAsync: false,
  // React đã tự escape khi hiển thị.
  interpolation: { escapeValue: false },
  react: { useSuspense: false },
})

// index.html viết sẵn tiêu đề tiếng Việt; người đã chọn tiếng Anh thì đổi ngay khi mở trang.
showLanguageOnPage(i18n.language)
showGeneralPageMeta()

export const changeAppLanguage = async (language: AppLanguage) => {
  try {
    browserStorage()?.setItem(LANGUAGE_STORAGE_KEY, language)
  } catch {
    // Chỉ là lần sau không nhớ lựa chọn.
  }
  await i18n.changeLanguage(language)
}

export const currentLanguage = (): AppLanguage => toAppLanguage(i18n.language)

export default i18n
