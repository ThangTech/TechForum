import { ApiError } from '../../../shared/api/client'
import { useAuth } from '../../auth/hooks/authState'
import { useBookmarkStatus, useToggleBookmark } from '../hooks/bookmarks'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { useToast } from '../../../shared/feedback/toastState'
import { openAuthDialog } from '../../auth/store/authDialogStore'
import { StarActionIcon } from '../../../shared/components/ActionIcons'
import { RailButton } from './RailButton'
import { useTranslation } from 'react-i18next'

// Lưu bài để đọc lại (trang "Đã lưu"). Dùng hình ngôi sao như các trang đọc bài quen thuộc; đây là lưu bài, không phải
// một kiểu chấm điểm, nên không đổi điểm hay danh tiếng của ai.
export const BookmarkButton = ({ topicId }: { topicId: string }) => {
  const { t } = useTranslation('interactions')
  const { user } = useAuth()
  const { showToast } = useToast()
  const statusQuery = useBookmarkStatus(topicId)
  const toggleMutation = useToggleBookmark(topicId)
  const status = statusQuery.data ?? null

  const toggle = async () => {
    if (!user) { openAuthDialog(); return }
    if (!status || toggleMutation.isPending) return
    try {
      await toggleMutation.mutateAsync(status.hasBookmark)
      showToast(status.hasBookmark ? t('bookmark.removed') : t('bookmark.saved'))
    } catch (requestError) {
      if (requestError instanceof ApiError && requestError.status === 401) { openAuthDialog(); return }
      showToast(getErrorMessage(requestError, t('bookmark.error')) ?? t('bookmark.error'), 'error')
    }
  }

  return (
    <RailButton
      count={status?.count ?? 0}
      disabled={!status && !statusQuery.isError}
      hint={statusQuery.isError ? t('bookmark.countError') : undefined}
      icon={<StarActionIcon filled={status?.hasBookmark} size={20} />}
      label={status?.hasBookmark ? t('bookmark.unsave') : t('bookmark.save')}
      loading={isInitialLoading(statusQuery) || toggleMutation.isPending}
      onClick={() => statusQuery.isError ? void statusQuery.refetch() : void toggle()}
      pressed={status?.hasBookmark ?? false}
    />
  )
}
