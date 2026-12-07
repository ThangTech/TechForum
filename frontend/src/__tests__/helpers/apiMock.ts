import { AxiosError, AxiosHeaders, type AxiosAdapter, type AxiosInstance, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios'
import { vi } from 'vitest'
import { apiClient } from '../../shared/api/client'

export interface FakeReply {
  status?: number
  data?: unknown
}

// Thay mạng thật bằng câu trả lời giả: adapter là chỗ axios gửi yêu cầu đi, nên interceptor và cách đổi lỗi vẫn chạy
// như thật. Các câu trả lời được dùng lần lượt, hết thì dùng lại câu cuối.
// Kiểm thử nạp lại module (vi.resetModules) thì truyền apiClient của bản vừa nạp.
export const mockApi = (replies: FakeReply | FakeReply[] = {}, client: AxiosInstance = apiClient) => {
  const queue = Array.isArray(replies) ? replies : [replies]
  const requests: InternalAxiosRequestConfig[] = []

  const adapter = vi.fn<AxiosAdapter>(async (config) => {
    // Chụp lại lúc gửi: lần gửi lại sau 401 sửa header trên chính object cấu hình của lần đầu.
    requests.push({ ...config, headers: new AxiosHeaders(config.headers) })
    const reply = queue[Math.min(requests.length - 1, queue.length - 1)] ?? {}
    const status = reply.status ?? 200
    const response: AxiosResponse = { data: reply.data ?? '', status, statusText: '', headers: {}, config }
    if (config.validateStatus && !config.validateStatus(status)) {
      const code = status < 500 ? AxiosError.ERR_BAD_REQUEST : AxiosError.ERR_BAD_RESPONSE
      throw new AxiosError(`Request failed with status code ${status}`, code, config, null, response)
    }
    return response
  })
  client.defaults.adapter = adapter

  return {
    adapter,
    requests,
    // Địa chỉ đầy đủ của yêu cầu thứ index.
    url: (index = 0) => `${requests[index].baseURL ?? ''}${requests[index].url ?? ''}`,
    // Nội dung JSON đã gửi (axios đã chuyển object thành chuỗi trước khi tới adapter).
    json: (index = 0): unknown => JSON.parse(String(requests[index].data)),
    header: (name: string, index = 0) => requests[index].headers.get(name),
  }
}

// Yêu cầu không có phản hồi: mất mạng (ERR_NETWORK) hoặc quá thời gian (ETIMEDOUT).
export const failApi = (code: string, client: AxiosInstance = apiClient) => {
  const adapter = vi.fn<AxiosAdapter>(async (config) => {
    throw new AxiosError('Không có phản hồi', code, config)
  })
  client.defaults.adapter = adapter
  return adapter
}
