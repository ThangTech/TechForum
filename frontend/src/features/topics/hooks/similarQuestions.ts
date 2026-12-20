import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useDebounce } from '../../../shared/hooks/useDebounce'
import { getSimilarQuestions } from '../api/similarQuestions'

const TYPING_DELAY_MS = 600
// Tiêu đề ngắn hơn mức này chưa đủ ý để so sánh (bằng độ dài tối thiểu khi đăng).
const MIN_TITLE_LENGTH = 10

// Câu hỏi đã có giống với tiêu đề đang gõ, tìm sau khi ngừng gõ. Đây chỉ là gợi ý nên lỗi thì bỏ qua.
export const useSimilarQuestions = (title: string) => {
  const searchedTitle = useDebounce(title.trim(), TYPING_DELAY_MS)
  const isLongEnough = searchedTitle.length >= MIN_TITLE_LENGTH

  const { data } = useQuery({
    queryKey: ['topics', 'similar-questions', searchedTitle],
    queryFn: ({ signal }) => getSimilarQuestions(searchedTitle, signal),
    enabled: isLongEnough,
    retry: false,
    // Giữ danh sách cũ trong lúc tìm lại, để khung không nhấp nháy khi đang gõ.
    placeholderData: keepPreviousData,
  })

  return isLongEnough ? data ?? [] : []
}
