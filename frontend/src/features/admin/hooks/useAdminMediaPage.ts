import { useState } from 'react'
import { useActionFeedback } from '../../../shared/hooks/useActionFeedback'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import type { PendingMedia } from '../types/adminMedia'
import { useApproveMedia, usePendingMedia, useRejectMedia } from './mediaQueries'

const PAGE_SIZE = 10

// Trang "Duyệt media": xem từng video chờ duyệt rồi cho hiện, hoặc gỡ khỏi bài kèm lý do (người đăng được báo).
export const useAdminMediaPage = () => {
  const [page, setPage] = useState(1)
  const mediaQuery = usePendingMedia(page, PAGE_SIZE)
  const approveMutation = useApproveMedia()
  const rejectMutation = useRejectMedia()
  const feedback = useActionFeedback()
  const [rejecting, setRejecting] = useState<PendingMedia | null>(null)
  const data = mediaQuery.data ?? null

  const approve = async (media: PendingMedia) => {
    if (approveMutation.isPending) return
    await feedback.run(() => approveMutation.mutateAsync(media.id), {
      success: `Đã duyệt video trong bài "${media.topic.title}". Người đọc đã xem được video.`,
      failure: 'Không thể duyệt video.',
    })
  }

  const askReject = (media: PendingMedia) => {
    feedback.clear()
    setRejecting(media)
  }

  // Lỗi của lần gỡ hiện ngay trong hộp thoại, nên ở đây cứ để lỗi đi tiếp.
  const confirmReject = async (reason: string) => {
    if (!rejecting) return
    await rejectMutation.mutateAsync({ id: rejecting.id, reason })
    feedback.setSuccess(`Đã gỡ video khỏi bài "${rejecting.topic.title}" và báo cho người đăng.`)
    setRejecting(null)
  }

  return {
    data,
    isLoading: isInitialLoading(mediaQuery),
    error: getErrorMessage(mediaQuery.error, 'Không thể tải hàng chờ duyệt.'),
    retry: () => void mediaQuery.refetch(),
    paging: data
      ? { page: data.page, pageSize: PAGE_SIZE, totalItems: data.totalItems, totalPages: data.totalPages, onChange: setPage }
      : null,
    feedback: { error: feedback.error, success: feedback.success },
    approve,
    approvingId: approveMutation.isPending ? approveMutation.variables : null,
    rejecting,
    askReject,
    closeReject: () => setRejecting(null),
    confirmReject,
  }
}
