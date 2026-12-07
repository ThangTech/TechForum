import { ApiError, apiRequest } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import type { RankedAuthor, RankedTopic, Ranking, RankingPeriod } from '../types/rankings'
import i18n from '../../../shared/i18n/i18n'

const periods: readonly string[] = ['day', 'week', 'month', 'all']

const isRankedTopic = (value: unknown): value is RankedTopic =>
  isRecord(value) &&
  typeof value.rank === 'number' &&
  typeof value.id === 'string' &&
  typeof value.title === 'string' &&
  (value.type === 'Article' || value.type === 'Question') &&
  isRecord(value.category) && typeof value.category.id === 'string' && typeof value.category.name === 'string' &&
  isRecord(value.author) && typeof value.author.id === 'string' && typeof value.author.displayName === 'string' &&
  typeof value.heat === 'number' &&
  typeof value.viewCount === 'number' &&
  typeof value.answerCount === 'number'

const isRankedAuthor = (value: unknown): value is RankedAuthor =>
  isRecord(value) &&
  typeof value.rank === 'number' &&
  typeof value.id === 'string' &&
  typeof value.displayName === 'string' &&
  (value.avatarUrl === null || typeof value.avatarUrl === 'string') &&
  (value.bio === null || typeof value.bio === 'string') &&
  typeof value.heat === 'number' &&
  typeof value.reputation === 'number' &&
  typeof value.followerCount === 'number'

const readRanking = <T>(data: unknown, isItem: (value: unknown) => value is T): Ranking<T> => {
  if (
    !isRecord(data) ||
    typeof data.period !== 'string' || !periods.includes(data.period) ||
    typeof data.generatedAtUtc !== 'string' ||
    !Array.isArray(data.items) || !data.items.every(isItem)
  ) {
    throw new ApiError(500, i18n.t('rankings:errors.ranking'))
  }
  return data as unknown as Ranking<T>
}

export interface TopicRankingFilters {
  period: RankingPeriod
  categoryId?: string
  limit: number
}

export const getTopicRanking = async (filters: TopicRankingFilters, signal?: AbortSignal): Promise<Ranking<RankedTopic>> => {
  const params = new URLSearchParams({ period: filters.period })
  if (filters.categoryId) params.set('categoryId', filters.categoryId)
  params.set('limit', String(filters.limit))
  const data = await apiRequest<unknown>(`/api/rankings/topics?${params}`, { signal })
  return readRanking(data, isRankedTopic)
}

export const getAuthorRanking = async (
  filters: { period: RankingPeriod; limit: number },
  signal?: AbortSignal,
): Promise<Ranking<RankedAuthor>> => {
  const params = new URLSearchParams({ period: filters.period, limit: String(filters.limit) })
  const data = await apiRequest<unknown>(`/api/rankings/authors?${params}`, { signal })
  return readRanking(data, isRankedAuthor)
}
