import { ApiError, apiRequest } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import i18n from '../../../shared/i18n/i18n'
import type { AssistantReply, AssistantTurn } from '../types/assistant'

const parseReply = (data: unknown): AssistantReply => {
  if (!isRecord(data) || typeof data.text !== 'string' || typeof data.html !== 'string') {
    throw new ApiError(500, i18n.t('topics:errors.assistant'))
  }
  return { text: data.text, html: data.html }
}

export const askAssistant = async (topicId: string, question: string, turns: AssistantTurn[]): Promise<AssistantReply> => {
  const history = turns.map((turn) => ({ question: turn.question, answer: turn.reply.text }))
  return parseReply(await apiRequest(`/api/assistant/topics/${topicId}/ask`, { method: 'POST', data: { question, history } }))
}

export const summarizeTopic = async (topicId: string): Promise<AssistantReply> =>
  parseReply(await apiRequest(`/api/assistant/topics/${topicId}/summary`, { method: 'POST' }))
