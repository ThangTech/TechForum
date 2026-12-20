import { useQueryClient } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { useUserScope } from '../../auth/hooks/userScope'
import { myMuteKey } from '../../moderation/hooks/myMute'
import { connectNotificationHub } from '../api/notificationHub'
import { notificationKeys, useNotifications } from './notifications'

// Chờ một chút rồi mới tải lại: nhiều tin tới liền nhau chỉ tải một lần, và server kịp ghi xong dữ liệu.
const RELOAD_DELAY_MS = 300

const useNotificationChannel = () => {
  const queryClient = useQueryClient()
  const { scope, isReady, isSignedIn } = useUserScope()

  useEffect(() => {
    if (!isReady || !isSignedIn) return
    let timer: number | undefined
    const disconnect = connectNotificationHub(() => {
      window.clearTimeout(timer)
      timer = window.setTimeout(() => {
        void queryClient.invalidateQueries({ queryKey: notificationKeys.all(scope) })
        // Lệnh cấm đăng bài cũng được báo qua thông báo, nên thanh báo đầu trang hiện hoặc mất ngay.
        void queryClient.invalidateQueries({ queryKey: myMuteKey(scope) })
      }, RELOAD_DELAY_MS)
    })

    return () => {
      window.clearTimeout(timer)
      disconnect()
    }
  }, [isReady, isSignedIn, queryClient, scope])
}

// Số chưa đọc trên chuông, và ringCount tăng mỗi khi có thông báo mới để chuông lắc.
export const useNotificationBell = () => {
  useNotificationChannel()
  const { data } = useNotifications(1, 1)
  const newestTime = data ? Date.parse(data.items[0]?.createdAtUtc ?? '') || 0 : null
  const [lastTime, setLastTime] = useState<number | null>(null)
  const [ringCount, setRingCount] = useState(0)

  if (newestTime !== null && newestTime !== lastTime) {
    setLastTime(newestTime)
    // Lần tải đầu tiên không phải thông báo mới.
    if (lastTime !== null && newestTime > lastTime) setRingCount(ringCount + 1)
  }

  return { unreadCount: data?.unreadCount ?? 0, ringCount }
}
