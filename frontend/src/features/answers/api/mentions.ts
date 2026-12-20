import { ApiError, apiRequest } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import i18n from '../../../shared/i18n/i18n'
import type { MentionCandidate } from '../types/mentions'

const isMentionCandidate = (value: unknown): value is MentionCandidate =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.displayName === 'string' &&
  (value.avatarUrl === null || typeof value.avatarUrl === 'string')

export const searchMentions = async (topicId: string, keyword: string, signal?: AbortSignal): Promise<MentionCandidate[]> => {
  const data: unknown = await apiRequest(`/api/topics/${topicId}/mentions?keyword=${encodeURIComponent(keyword)}`, { signal })
  if (!Array.isArray(data) || !data.every(isMentionCandidate)) {
    throw new ApiError(500, i18n.t('errors.unknown'))
  }

  return data
}
