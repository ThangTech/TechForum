import axios, { AxiosError, type InternalAxiosRequestConfig } from 'axios'
import i18n, { currentLanguage } from '../i18n/i18n'
import { isRecord } from './guards'
import { getProblemMessage } from './problemMessage'
import type { ApiAuthHandlers, ApiRequestOptions, ProblemDetails } from '../types/client'

declare module 'axios' {
  interface AxiosRequestConfig {
    // Đăng nhập, đăng ký, làm mới và đăng xuất: không gửi token, không làm mới sau 401.
    skipAuth?: boolean
    // Đã gửi lại một lần với token mới; 401 lần này là lỗi thật.
    authRetried?: boolean
  }
}

const configuredBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim()

// Where the API is. "http://localhost:5045" while developing (the API runs alone on its own port). "/" when the site
// and the API are served from the same address, as in the Docker containers where nginx sends /api and /media to the
// API: the address becomes empty and every request uses a path such as "/api/topics".
export const getApiBaseUrl = (configured: string | undefined): string =>
  (configured || 'http://localhost:5045').replace(/\/$/, '')

export const apiBaseUrl = getApiBaseUrl(configuredBaseUrl)

// API trên Render (gói miễn phí) và Azure SQL đều ngủ khi vắng người; yêu cầu đầu tiên lúc đánh thức có thể mất gần
// một phút, nên không đặt ngắn hơn.
export const API_TIMEOUT_MS = 60_000
// Tải ảnh, video (video tới 20 MB) trên mạng chậm.
export const UPLOAD_TIMEOUT_MS = 5 * 60_000

export class ApiError extends Error {
  readonly status: number
  readonly fieldErrors: Record<string, string[]>

  constructor(status: number, message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

export const apiClient = axios.create({
  baseURL: apiBaseUrl,
  timeout: API_TIMEOUT_MS,
  // Gửi cookie HttpOnly chứa refresh token tới /api/auth/refresh và /api/auth/logout.
  withCredentials: true,
  headers: { Accept: 'application/json' },
  // Quá thời gian thì axios báo mã ETIMEDOUT, tách khỏi ECONNABORTED (trình duyệt tự hủy yêu cầu).
  transitional: { clarifyTimeoutError: true },
})

let authHandlers: ApiAuthHandlers | null = null

export const configureApiAuth = (handlers: ApiAuthHandlers | null) => {
  authHandlers = handlers
}

const readBearerToken = (config: InternalAxiosRequestConfig): string | null => {
  const header = config.headers.get('Authorization')
  return typeof header === 'string' ? header.replace(/^Bearer /, '') : null
}

const toApiError = (error: unknown): unknown => {
  // Yêu cầu bị hủy (React Query bỏ truy vấn cũ) giữ nguyên để React Query tự bỏ qua; lỗi khác không phải của axios
  // (ví dụ lỗi khi làm mới phiên) cũng giữ nguyên.
  if (axios.isCancel(error) || !axios.isAxiosError(error)) return error

  if (error.response) {
    const { status, data } = error.response
    // nginx có thể trả trang HTML (502), khi đó không có ProblemDetails.
    const problem = isRecord(data) ? (data as ProblemDetails) : null
    // Never the English title that ASP.NET writes by itself: see getProblemMessage.
    return new ApiError(status, getProblemMessage(problem, status), problem?.errors)
  }

  if (error.code === AxiosError.ETIMEDOUT) {
    return new ApiError(0, i18n.t('common:errors.timeout'))
  }

  return new ApiError(0, i18n.t('common:errors.network'))
}

// Gắn ngôn ngữ đang chọn (API trả câu báo lỗi theo ngôn ngữ này) và access token hiện tại.
// Lần gửi lại sau khi làm mới đã có token mới sẵn.
apiClient.interceptors.request.use(async (config) => {
  // Khu quản trị không dịch nên luôn nhận câu tiếng Việt.
  config.headers.set('Accept-Language', config.url?.startsWith('/api/admin') ? 'vi' : currentLanguage())
  if (config.skipAuth || config.authRetried || !authHandlers) return config

  const accessToken = await authHandlers.getAccessToken()
  if (accessToken) config.headers.set('Authorization', `Bearer ${accessToken}`)
  return config
})

// Access token hết hạn (401): làm mới một lần rồi gửi lại đúng yêu cầu đó. Mọi lỗi còn lại thành ApiError.
apiClient.interceptors.response.use(undefined, async (error: unknown) => {
  if (axios.isAxiosError(error) && error.config && error.response?.status === 401) {
    const config = error.config
    if (!config.skipAuth && !config.authRetried && authHandlers) {
      const refreshedToken = await authHandlers.refreshAccessToken()
      if (refreshedToken && refreshedToken !== readBearerToken(config)) {
        config.authRetried = true
        config.headers.set('Authorization', `Bearer ${refreshedToken}`)
        return apiClient.request(config)
      }
    }
  }

  throw toApiError(error)
})

export const apiRequest = async <T>(path: string, options: ApiRequestOptions = {}): Promise<T> => {
  const response = await apiClient.request<T>({ url: path, ...options })
  // 204, hoặc 202 không có nội dung: axios trả chuỗi rỗng.
  return (response.status === 204 || response.data === '' ? undefined : response.data) as T
}
