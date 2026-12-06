import { useEffect, useRef, useState } from 'react'
import { listScrollDelta, pickActiveHeading } from '../utils/activeHeading'

// Mục lục tô sáng đề mục người đọc đang xem. Nghe sự kiện cuộn của trang nhưng mỗi khung hình chỉ tính một lần.
// Khi dòng đang đọc bị khuất trong danh sách mục lục dài, chỉ cuộn danh sách đó, không đụng vị trí cuộn của trang.
export const useActiveHeading = (headingIds: string[]) => {
  const [activeId, setActiveId] = useState<string | null>(null)
  const listRef = useRef<HTMLOListElement>(null)
  // Mảng id mới mỗi lần render; so bằng chuỗi để không gắn lại sự kiện khi đề mục không đổi.
  const idsKey = headingIds.join(' ')

  useEffect(() => {
    if (!idsKey) return undefined
    const ids = idsKey.split(' ')
    let frame = 0

    const update = () => {
      frame = 0
      const positions = ids.flatMap((id) => {
        const element = document.getElementById(id)
        return element ? [{ id, top: element.getBoundingClientRect().top }] : []
      })
      setActiveId(pickActiveHeading(positions))
    }
    const schedule = () => {
      if (frame === 0) frame = window.requestAnimationFrame(update)
    }

    schedule()
    window.addEventListener('scroll', schedule, { passive: true })
    window.addEventListener('resize', schedule)
    return () => {
      window.removeEventListener('scroll', schedule)
      window.removeEventListener('resize', schedule)
      if (frame !== 0) window.cancelAnimationFrame(frame)
    }
  }, [idsKey])

  useEffect(() => {
    const list = listRef.current
    if (!list || !activeId) return
    const item = list.querySelector<HTMLElement>(`[data-heading-id="${CSS.escape(activeId)}"]`)
    if (!item) return
    // Mục lục đang ẩn (màn hẹp hoặc đang thu gọn) thì cả hai khung đều bằng 0 nên không cuộn.
    const delta = listScrollDelta(list.getBoundingClientRect(), item.getBoundingClientRect())
    if (delta !== 0) list.scrollTop += delta
  }, [activeId])

  return { activeId, listRef }
}
