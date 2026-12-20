import type { HubConnection } from '@microsoft/signalr'
import { getAccessToken } from '../../auth/api/session'
import { apiBaseUrl } from '../../../shared/api/client'

// Vercel không chuyển tiếp được WebSocket, nên bản production nối thẳng tới địa chỉ của API (VITE_HUB_BASE_URL).
const hubBaseUrl = import.meta.env.VITE_HUB_BASE_URL?.trim().replace(/\/$/, '') || apiBaseUrl

// Nghe tin "thông báo vừa thay đổi" từ server. Trả về hàm ngắt kết nối.
// Không nối được thì trang vẫn chạy bình thường, chỉ là thông báo mới hiện khi tải lại trang.
export const connectNotificationHub = (onChanged: () => void): (() => void) => {
  let connection: HubConnection | null = null
  let isClosed = false

  const start = async () => {
    // Thư viện chỉ tải khi đã đăng nhập, khách không phải tải.
    const signalR = await import('@microsoft/signalr')
    if (isClosed) return
    connection = new signalR.HubConnectionBuilder()
      .withUrl(`${hubBaseUrl}/hubs/notifications`, {
        skipNegotiation: true,
        transport: signalR.HttpTransportType.WebSockets,
        accessTokenFactory: async () => (await getAccessToken()) ?? '',
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.None)
      .build()
    connection.on('NotificationsChanged', onChanged)
    connection.onreconnected(onChanged)
    await connection.start()
  }

  // SignalR chỉ tự nối lại vài lần. Máy ngủ lâu thì nối lại khi người dùng quay về tab.
  const reconnectWhenVisible = () => {
    if (document.visibilityState !== 'visible' || connection?.state !== 'Disconnected') return
    connection.start().then(onChanged).catch(() => undefined)
  }

  start().catch(() => undefined)
  document.addEventListener('visibilitychange', reconnectWhenVisible)

  return () => {
    isClosed = true
    document.removeEventListener('visibilitychange', reconnectWhenVisible)
    void connection?.stop()
  }
}
