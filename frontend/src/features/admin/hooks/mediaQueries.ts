import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { topicKeys } from '../../topics/hooks/topics'
import { approveMedia, getPendingMedia, rejectMedia } from '../api/adminMedia'
import { adminKeys, useAdminQueryState, useInvalidateAdminData } from './adminKeys'

// Dữ liệu của trang "Duyệt media": các video chờ duyệt, cũ nhất trước.
export const usePendingMedia = (page: number, pageSize: number) => {
  const { scope, isEnabled } = useAdminQueryState()

  return useQuery({
    queryKey: adminKeys.pendingMedia(scope, page, pageSize),
    queryFn: ({ signal }) => getPendingMedia(page, pageSize, signal),
    enabled: isEnabled,
  })
}

// Duyệt hoặc gỡ đổi cả dữ liệu công khai (bài vừa lên, video vừa hiện hoặc bị gỡ), nên ngoài hàng chờ và nhật ký
// quản trị, danh sách và chi tiết bài cũng tải lại, kể cả khi vừa xem trong vòng 30 giây.
const useInvalidateAfterReview = () => {
  const queryClient = useQueryClient()
  const invalidateAdminData = useInvalidateAdminData()

  return () => {
    void invalidateAdminData()
    void queryClient.invalidateQueries({ queryKey: topicKeys.all })
  }
}

export const useApproveMedia = () => {
  const invalidateAfterReview = useInvalidateAfterReview()

  return useMutation({
    mutationFn: (id: string) => approveMedia(id),
    onSuccess: invalidateAfterReview,
  })
}

export const useRejectMedia = () => {
  const invalidateAfterReview = useInvalidateAfterReview()

  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason: string }) => rejectMedia(id, reason),
    onSuccess: invalidateAfterReview,
  })
}
