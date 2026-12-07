import { useListParams } from '../../../shared/hooks/useListParams'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { useMyActivity } from './activity'
import i18n from '../../../shared/i18n/i18n'

const PAGE_SIZE = 20

// The page "my activity": what the member did lately, page by page.
export const useActivityPage = () => {
  const list = useListParams()
  const activityQuery = useMyActivity(list.page, PAGE_SIZE)

  return {
    data: activityQuery.data ?? null,
    isLoading: isInitialLoading(activityQuery),
    error: getErrorMessage(activityQuery.error, i18n.t('members:activity.loadError')),
    reload: () => void activityQuery.refetch(),
    changePage: list.changePage,
  }
}
