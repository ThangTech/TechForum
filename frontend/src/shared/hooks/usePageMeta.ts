import { useEffect } from 'react'
import { showGeneralPageMeta } from '../i18n/i18n'

const siteName = 'TechForum'

// Tiêu đề tab và mô tả của trang (Google hiện hai dòng này trong kết quả tìm kiếm).
// Rời trang thì trả lại tiêu đề và mô tả chung của trang web, theo ngôn ngữ đang chọn.
export const usePageMeta = (title: string | undefined, description: string | undefined) => {
  useEffect(() => {
    if (!title) return
    const descriptionTag = document.querySelector<HTMLMetaElement>('meta[name="description"]')
    document.title = `${title} · ${siteName}`
    if (descriptionTag && description) descriptionTag.content = description
    return showGeneralPageMeta
  }, [description, title])
}
