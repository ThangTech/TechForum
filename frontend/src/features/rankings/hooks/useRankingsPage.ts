import { useSearchParams } from 'react-router-dom'
import { useCategories } from '../../catalog/hooks/categories'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { isGuid } from '../../../shared/utils/ids'
import { withChanges } from '../../../shared/utils/searchParams'
import type { RankingPeriod } from '../types/rankings'
import { defaultPeriod, parsePeriod } from '../utils/rankingLogic'
import { useAuthorRanking, useTopicRanking } from './rankings'

const topicLimit = 50
const authorLimit = 20

// Trang Bảng xếp hạng: khoảng thời gian và chuyên mục nằm trên địa chỉ (?period=month&categoryId=...).
export const useRankingsPage = () => {
  const [searchParams, setSearchParams] = useSearchParams()
  const period = parsePeriod(searchParams.get('period'))
  const rawCategoryId = searchParams.get('categoryId')
  const categoryId = isGuid(rawCategoryId) ? rawCategoryId : undefined

  const categoriesQuery = useCategories()
  const topicsQuery = useTopicRanking(period, categoryId, topicLimit)
  const authorsQuery = useAuthorRanking(period, authorLimit)

  const update = (changes: Record<string, string>) =>
    setSearchParams(withChanges(searchParams, changes, false), { replace: true, preventScrollReset: true })

  return {
    period,
    categoryId,
    categories: categoriesQuery.data ?? [],
    topics: {
      ranking: topicsQuery.data ?? null,
      isLoading: isInitialLoading(topicsQuery),
      isUpdating: topicsQuery.isFetching && topicsQuery.data !== undefined,
      error: getErrorMessage(topicsQuery.error),
      retry: () => void topicsQuery.refetch(),
    },
    authors: {
      ranking: authorsQuery.data ?? null,
      isLoading: isInitialLoading(authorsQuery),
      isUpdating: authorsQuery.isFetching && authorsQuery.data !== undefined,
      error: getErrorMessage(authorsQuery.error),
      retry: () => void authorsQuery.refetch(),
    },
    changePeriod: (next: RankingPeriod) => update({ period: next === defaultPeriod ? '' : next }),
    changeCategory: (next: string | undefined) => update({ categoryId: next ?? '' }),
  }
}
