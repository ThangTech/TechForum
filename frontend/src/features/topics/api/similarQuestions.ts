import { ApiError, apiRequest } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import i18n from '../../../shared/i18n/i18n'
import type { SimilarQuestion } from '../types/similarQuestions'

const isSimilarQuestion = (value: unknown): value is SimilarQuestion =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.title === 'string' &&
  typeof value.answerCount === 'number' &&
  typeof value.isSolved === 'boolean'

export const getSimilarQuestions = async (title: string, signal?: AbortSignal): Promise<SimilarQuestion[]> => {
  const data: unknown = await apiRequest(`/api/similar-questions?title=${encodeURIComponent(title)}`, { signal })
  if (!Array.isArray(data) || !data.every(isSimilarQuestion)) {
    throw new ApiError(500, i18n.t('topics:errors.similar'))
  }

  return data
}
