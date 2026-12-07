import { ApiError, apiRequest } from '../../../shared/api/client'

import { isRecord } from '../../../shared/api/guards'
import type { RelatedTopic } from '../types/relatedTopics'
import i18n from '../../../shared/i18n/i18n'

const isRelatedTopic = (value: unknown): value is RelatedTopic =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.title === 'string' &&
  typeof value.summary === 'string' &&
  (value.type === 'article' || value.type === 'question') &&
  isRecord(value.category) &&
  typeof value.category.id === 'string' &&
  typeof value.category.name === 'string' &&
  typeof value.category.slug === 'string' &&
  isRecord(value.author) &&
  typeof value.author.id === 'string' &&
  typeof value.author.displayName === 'string' &&
  typeof value.publishedAtUtc === 'string' &&
  Number.isInteger(value.sharedTagCount) && Number(value.sharedTagCount) >= 0 &&
  typeof value.isSameCategory === 'boolean' &&
  Number.isInteger(value.viewCount) && Number(value.viewCount) >= 0 &&
  Number.isInteger(value.score) &&
  typeof value.scoreHidden === 'boolean'

export const getRelatedTopics = async (topicId: string, signal?: AbortSignal): Promise<RelatedTopic[]> => {
  const data: unknown = await apiRequest(`/api/topics/${topicId}/related`, { signal })
  if (!Array.isArray(data) || data.length > 5 || !data.every(isRelatedTopic)) {
    throw new ApiError(500, i18n.t('topics:errors.related'))
  }

  return data
}
