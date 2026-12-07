import { useListParams } from '../../../shared/hooks/useListParams'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import type { CreatorMetricKey, CreatorRange, CreatorTopicSort } from '../types/creator'
import {
  getCreatorMetrics,
  describeChange,
  readCreatorMetric,
  readCreatorRange,
  readCreatorSort,
} from '../utils/creatorMetrics'
import { useCreatorOverview, useCreatorTopics } from './creator'
import i18n from '../../../shared/i18n/i18n'

const PAGE_SIZE = 10

// Trang "Trung tâm sáng tác": khoảng ngày, số liệu đang xem trên biểu đồ, cách sắp xếp và trang của bảng
// đều nằm trên địa chỉ (?days=&metric=&sort=&page=) để tải lại hay gửi link vẫn giữ nguyên.
export const useCreatorCenterPage = () => {
  const list = useListParams()
  const days = readCreatorRange(list.read('days'))
  const sort = readCreatorSort(list.read('sort'))
  const metric = readCreatorMetric(list.read('metric'))
  const overviewQuery = useCreatorOverview(days)
  const topicsQuery = useCreatorTopics({ days, sort, page: list.page, pageSize: PAGE_SIZE })
  const overview = overviewQuery.data ?? null

  const creatorMetrics = getCreatorMetrics()
  const cards = overview
    ? creatorMetrics.map((info) => ({
        ...info,
        value: overview.period[info.key],
        total: overview.totals[info.key],
        change: describeChange(overview.period[info.key], overview.previousPeriod[info.key]),
      }))
    : []
  const selectedMetric = creatorMetrics.find((info) => info.key === metric) ?? creatorMetrics[0]

  return {
    days,
    sort,
    metric: selectedMetric,
    overview,
    cards,
    isOverviewLoading: isInitialLoading(overviewQuery),
    overviewError: getErrorMessage(overviewQuery.error, i18n.t('creator:errors.overviewLoad')),
    retryOverview: () => void overviewQuery.refetch(),
    topics: topicsQuery.data ?? null,
    isTopicsLoading: isInitialLoading(topicsQuery),
    topicsError: getErrorMessage(topicsQuery.error, i18n.t('creator:errors.topicsLoad')),
    retryTopics: () => void topicsQuery.refetch(),
    // Giá trị mặc định không ghi lên địa chỉ.
    changeDays: (value: CreatorRange) => list.change({ days: value === 30 ? '' : String(value) }),
    changeSort: (value: CreatorTopicSort) => list.change({ sort: value === 'newest' ? '' : value }),
    changeMetric: (value: CreatorMetricKey) => list.change({ metric: value === 'viewCount' ? '' : value }, false),
    changePage: list.changePage,
  }
}
