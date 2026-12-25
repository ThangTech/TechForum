import { useMutation } from '@tanstack/react-query'
import { useState, type MouseEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { useUserScope } from '../../auth/hooks/userScope'
import { askAssistant, summarizeTopic } from '../api/assistant'
import type { AssistantRequest, AssistantTurn } from '../types/assistant'

// API nhận câu hỏi tối đa 2.000 ký tự. Khối code dài thì gửi phần đầu, vì trợ lý đã có cả bài.
const MAX_CODE_LENGTH = 1_500
// API chỉ dùng ba lượt gần nhất.
const TURNS_SENT = 3

// Cuộc trò chuyện với trợ lý AI về một bài. Chỉ giữ trong bộ nhớ của trang, tải lại trang là mất.
export const useTopicAssistant = (topicId: string) => {
  const { t } = useTranslation('topics')
  const { scope, isSignedIn } = useUserScope()
  const [isOpen, setIsOpen] = useState(false)
  // Bề ngang người dùng đã kéo; giữ ở đây để đóng rồi mở lại vẫn như cũ.
  const [width, setWidth] = useState(400)
  // Tách theo người dùng và theo bài, để chuyển bài hay đổi tài khoản thì không thấy nhầm cuộc trò chuyện khác.
  const conversationId = `${scope}/${topicId}`
  const [conversations, setConversations] = useState<Record<string, AssistantTurn[]>>({})
  const turns = conversations[conversationId] ?? []

  const mutation = useMutation({
    mutationFn: ({ question, isSummary }: AssistantRequest & { conversationId: string }) =>
      isSummary ? summarizeTopic(topicId) : askAssistant(topicId, question, turns.slice(-TURNS_SENT)),
    onSuccess: (reply, { conversationId: id, question }) =>
      setConversations((current) => ({ ...current, [id]: [...(current[id] ?? []), { question, reply }] })),
  })
  const isCurrent = mutation.variables?.conversationId === conversationId

  const send = (question: string, isSummary = false) => {
    setIsOpen(true)
    if (!isSignedIn || mutation.isPending || !question.trim()) return
    mutation.mutate({ question: question.trim(), isSummary, conversationId })
  }

  // Nút "Giải thích code" nằm trong HTML của bài nên bắt sự kiện ở khung bao ngoài.
  const explainClickedCode = (event: MouseEvent<HTMLElement>) => {
    const button = (event.target as HTMLElement).closest('.code-explain')
    const code = button?.nextElementSibling?.textContent?.trim()
    if (code) send(`${t('assistant.explainCodeQuestion')}\n\n${code.slice(0, MAX_CODE_LENGTH)}`)
  }

  return {
    isOpen,
    open: () => setIsOpen(true),
    close: () => setIsOpen(false),
    width,
    setWidth,
    isSignedIn,
    turns,
    // Câu vừa gửi, còn hiện trong lúc chờ và khi lỗi để người hỏi gửi lại.
    lastRequest: isCurrent && !mutation.isSuccess ? mutation.variables : undefined,
    isPending: mutation.isPending,
    error: isCurrent ? getErrorMessage(mutation.error) : null,
    ask: (question: string) => send(question),
    summarize: () => send(t('assistant.summarize'), true),
    retry: () => mutation.variables && send(mutation.variables.question, mutation.variables.isSummary),
    explainClickedCode,
  }
}

export type TopicAssistant = ReturnType<typeof useTopicAssistant>
