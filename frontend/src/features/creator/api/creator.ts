import { ApiError, apiRequest } from '../../../shared/api/client'
import { hasPaging, isRecord } from '../../../shared/api/guards'
import type {
  CreatorDay,
  CreatorMetricKey,
  CreatorMetrics,
  CreatorOverview,
  CreatorRange,
  CreatorTopic,
  CreatorTopicFilters,
  CreatorTopicPage,
} from '../types/creator'
import i18n from '../../../shared/i18n/i18n'

const metricKeys: readonly CreatorMetricKey[] = ['viewCount', 'upvoteCount', 'bookmarkCount', 'answerCount', 'followerCount']

const isMetrics = (value: unknown): value is CreatorMetrics =>
  isRecord(value) && metricKeys.every((key) => typeof value[key] === 'number')

const isDay = (value: unknown): value is CreatorDay =>
  isMetrics(value) && typeof (value as Record<string, unknown>).date === 'string'

const isCreatorTopic = (value: unknown): value is CreatorTopic =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.title === 'string' &&
  (value.type === 'Article' || value.type === 'Question') &&
  typeof value.publishedAtUtc === 'string' &&
  typeof value.periodViewCount === 'number' &&
  typeof value.viewCount === 'number' &&
  typeof value.answerCount === 'number' &&
  typeof value.upvoteCount === 'number' &&
  typeof value.bookmarkCount === 'number' &&
  typeof value.scoreHidden === 'boolean'

export const getCreatorOverview = async (days: CreatorRange, signal?: AbortSignal): Promise<CreatorOverview> => {
  const data = await apiRequest<unknown>(`/api/creator/overview?days=${days}`, { signal })
  if (
    !isRecord(data) ||
    typeof data.days !== 'number' ||
    typeof data.startDate !== 'string' ||
    typeof data.endDate !== 'string' ||
    typeof data.timeZone !== 'string' ||
    typeof data.topicCount !== 'number' ||
    !isMetrics(data.totals) ||
    !isMetrics(data.period) ||
    !isMetrics(data.previousPeriod) ||
    !Array.isArray(data.series) || !data.series.every(isDay)
  ) {
    throw new ApiError(500, i18n.t('creator:errors.overview'))
  }
  return data as unknown as CreatorOverview
}

export const getCreatorTopics = async (filters: CreatorTopicFilters, signal?: AbortSignal): Promise<CreatorTopicPage> => {
  const params = new URLSearchParams({
    days: String(filters.days),
    sort: filters.sort,
    page: String(filters.page),
    pageSize: String(filters.pageSize),
  })
  const data = await apiRequest<unknown>(`/api/creator/topics?${params}`, { signal })
  if (!isRecord(data) || !Array.isArray(data.items) || !data.items.every(isCreatorTopic) || !hasPaging(data)) {
    throw new ApiError(500, i18n.t('creator:errors.topics'))
  }
  return data as unknown as CreatorTopicPage
}
