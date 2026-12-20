import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useToast } from '../../../shared/feedback/toastState'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import i18n from '../../../shared/i18n/i18n'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import type { NotificationItem } from '../types/notifications'
import { safeNotificationLink } from '../utils/notificationLink'
import { useMarkAllNotificationsRead, useMarkNotificationRead, useNotifications } from './notifications'

const INBOX_SIZE = 8

// Hộp thư thả xuống từ chuông: vài thông báo mới nhất, lọc chưa đọc và đánh dấu đã đọc.
export const useNotificationInbox = (onClose: () => void) => {
  const navigate = useNavigate()
  const { showToast } = useToast()
  const [unreadOnly, setUnreadOnly] = useState(false)
  const query = useNotifications(1, INBOX_SIZE, unreadOnly)
  const markRead = useMarkNotificationRead()
  const markAllRead = useMarkAllNotificationsRead()

  const showError = (error: unknown) => {
    showToast(getActionError(error, i18n.t('notifications:markReadError')), 'error')
  }

  // Mở nội dung ngay, việc đánh dấu đã đọc chạy phía sau.
  const open = (item: NotificationItem) => {
    if (!item.readAtUtc) markRead.mutate(item.id, { onError: showError })
    onClose()
    navigate(safeNotificationLink(item.link))
  }

  return {
    unreadOnly,
    setUnreadOnly,
    items: query.data?.items ?? [],
    unreadCount: query.data?.unreadCount ?? 0,
    isLoading: isInitialLoading(query),
    error: getErrorMessage(query.error, i18n.t('notifications:loadError')),
    retry: () => void query.refetch(),
    open,
    markAllRead: () => markAllRead.mutate(undefined, { onError: showError }),
    isMarkingAll: markAllRead.isPending,
  }
}
