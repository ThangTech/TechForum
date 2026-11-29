import { useMutation, useQuery } from '@tanstack/react-query'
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

export const useApproveMedia = () => {
  const invalidateAdminData = useInvalidateAdminData()

  return useMutation({
    mutationFn: (id: string) => approveMedia(id),
    // Hàng chờ và nhật ký quản trị tải lại.
    onSuccess: () => { void invalidateAdminData() },
  })
}

export const useRejectMedia = () => {
  const invalidateAdminData = useInvalidateAdminData()

  return useMutation({
    mutationFn: ({ id, reason }: { id: string; reason: string }) => rejectMedia(id, reason),
    onSuccess: () => { void invalidateAdminData() },
  })
}
