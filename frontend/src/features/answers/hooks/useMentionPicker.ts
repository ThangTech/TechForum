import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useState, type KeyboardEvent } from 'react'
import { useDebounce } from '../../../shared/hooks/useDebounce'
import { normalizeForSearch } from '../../../shared/utils/searchText'
import { useUserScope, userKey } from '../../auth/hooks/userScope'
import { searchMentions } from '../api/mentions'
import type { MentionCandidate, MentionTarget } from '../types/mentions'
import { createMentionNode } from '../utils/mentionNode'

const TYPING_DELAY_MS = 200
// Dài hơn thì người viết đang viết câu bình thường sau dấu @, không phải đang gõ tên.
const MAX_KEYWORD_LENGTH = 30

// Gõ @ trong ô trả lời để chọn thành viên: giữ đoạn đang gõ, danh sách gợi ý và dòng đang chọn.
export const useMentionPicker = (topicId: string) => {
  const { scope } = useUserScope()
  const [target, setTarget] = useState<MentionTarget | null>(null)
  const [activeIndex, setActiveIndex] = useState(0)
  const keyword = useDebounce(target?.keyword ?? '', TYPING_DELAY_MS)

  const [extension] = useState(() => createMentionNode((next) => {
    setTarget(next)
    setActiveIndex(0)
  }))

  const { data } = useQuery({
    queryKey: userKey(scope, 'topics', topicId, 'mentions', keyword),
    queryFn: ({ signal }) => searchMentions(topicId, keyword, signal),
    enabled: target !== null && keyword.length <= MAX_KEYWORD_LENGTH,
    retry: false,
    placeholderData: keepPreviousData,
  })
  const isTypingName = target !== null && target.keyword.length <= MAX_KEYWORD_LENGTH
  // Trong lúc chờ tải, data còn là danh sách của chữ gõ trước: lọc lại để gõ nhanh rồi Enter không chọn nhầm người.
  const typedName = normalizeForSearch(target?.keyword ?? '')
  const members = isTypingName
    ? (data ?? []).filter((member) => normalizeForSearch(member.displayName).includes(typedName))
    : []

  const choose = (member: MentionCandidate) => target?.insert(member)

  // Gắn ở khung bọc ô soạn (onKeyDownCapture) nên chạy trước trình soạn thảo: phím nào danh sách đã dùng thì ô soạn không
  // nhận nữa, ví dụ Enter chọn tên chứ không xuống dòng.
  const handleKeyDown = (event: KeyboardEvent) => {
    if (members.length === 0) return
    if (event.key === 'ArrowDown') setActiveIndex((activeIndex + 1) % members.length)
    else if (event.key === 'ArrowUp') setActiveIndex((activeIndex - 1 + members.length) % members.length)
    else if (event.key === 'Enter' || event.key === 'Tab') choose(members[activeIndex] ?? members[0])
    else if (event.key === 'Escape') setTarget(null)
    else return
    event.preventDefault()
    event.stopPropagation()
  }

  return { extension, members, activeIndex, choose, handleKeyDown, getRect: target?.getRect }
}
