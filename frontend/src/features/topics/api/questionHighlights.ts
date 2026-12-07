import { ApiError, apiRequest } from '../../../shared/api/client'
import type { QuestionHighlight, QuestionHighlights } from '../types/questionHighlights'
import i18n from '../../../shared/i18n/i18n'

const isHighlight = (value: unknown): value is QuestionHighlight => {
  if (typeof value !== 'object' || value === null) return false
  const item = value as Record<string, unknown>
  return typeof item.id === 'string' && typeof item.title === 'string' &&
    typeof item.answerCount === 'number' && typeof item.publishedAtUtc === 'string'
}

export const getQuestionHighlights = async (signal?: AbortSignal): Promise<QuestionHighlights> => {
  const data = await apiRequest<unknown>('/api/question-highlights?periodDays=30&limit=5', { signal })
  if (typeof data !== 'object' || data === null) throw new ApiError(500, i18n.t('topics:errors.highlights'))
  const result = data as Record<string, unknown>
  if (!Array.isArray(result.latest) || !result.latest.every(isHighlight) ||
      !Array.isArray(result.mostAnswered) || !result.mostAnswered.every(isHighlight) ||
      typeof result.periodDays !== 'number') {
    throw new ApiError(500, i18n.t('topics:errors.highlights'))
  }
  return result as unknown as QuestionHighlights
}
