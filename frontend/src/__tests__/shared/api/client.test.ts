import { AxiosError } from 'axios'
import { afterEach, describe, expect, it, vi } from 'vitest'
import {
  API_TIMEOUT_MS,
  ApiError,
  apiRequest,
  configureApiAuth,
  getApiBaseUrl,
  UPLOAD_TIMEOUT_MS,
} from '../../../shared/api/client'
import { failApi, mockApi } from '../../helpers/apiMock'

afterEach(() => {
  configureApiAuth(null)
})

describe('apiRequest', () => {
  it('sends a write request once, as JSON with credentials and no CSRF token', async () => {
    const api = mockApi({ data: { saved: true } })

    await expect(apiRequest('/api/example', {
      method: 'PUT',
      data: { value: 1 },
    })).resolves.toEqual({ saved: true })

    expect(api.adapter).toHaveBeenCalledTimes(1)
    expect(api.url()).toMatch(/\/api\/example$/)
    expect(api.requests[0].method).toBe('put')
    expect(api.requests[0].withCredentials).toBe(true)
    expect(api.header('Content-Type')).toBe('application/json')
    expect(api.header('Accept')).toBe('application/json')
    expect(api.header('X-CSRF-TOKEN')).toBeUndefined()
    expect(api.json()).toEqual({ value: 1 })
  })

  it('waits the default time, or longer when a request asks for it', async () => {
    const api = mockApi({ data: { ok: true } })

    await apiRequest('/api/example')
    await apiRequest('/api/media/videos', { method: 'POST', data: new FormData(), timeout: UPLOAD_TIMEOUT_MS })

    expect(api.requests[0].timeout).toBe(API_TIMEOUT_MS)
    expect(api.requests[1].timeout).toBe(UPLOAD_TIMEOUT_MS)
    expect(api.requests[1].data).toBeInstanceOf(FormData)
  })

  it('returns undefined for a successful empty response', async () => {
    mockApi({ status: 204 })

    await expect(apiRequest('/api/example', { method: 'DELETE' })).resolves.toBeUndefined()
  })

  it('maps validation problem details to ApiError', async () => {
    mockApi({
      status: 400,
      data: { title: 'Dữ liệu chưa hợp lệ', errors: { displayName: ['Tên hiển thị quá ngắn.'] } },
    })

    const request = apiRequest('/api/example')
    await expect(request).rejects.toBeInstanceOf(ApiError)
    await expect(request).rejects.toMatchObject({
      status: 400,
      // With no "detail", the first message of a field is shown: it says what is wrong.
      message: 'Tên hiển thị quá ngắn.',
      fieldErrors: { displayName: ['Tên hiển thị quá ngắn.'] },
    })
  })

  it('never shows the English title of ASP.NET for a validation error', async () => {
    mockApi({
      status: 400,
      data: { title: 'One or more validation errors occurred.', errors: { title: ['The Title field is required.'] } },
    })

    await expect(apiRequest('/api/example')).rejects.toMatchObject({
      status: 400,
      message: 'Dữ liệu gửi lên chưa hợp lệ. Vui lòng kiểm tra lại.',
    })
  })

  it('gives the message of the status when the server answers with an HTML page', async () => {
    mockApi({ status: 502, data: '<html>Bad Gateway</html>' })

    await expect(apiRequest('/api/example')).rejects.toMatchObject({
      status: 502,
      message: 'Máy chủ chưa phản hồi. Vui lòng thử lại sau.',
    })
  })

  it('maps a network failure to an ApiError with status 0', async () => {
    failApi(AxiosError.ERR_NETWORK)

    await expect(apiRequest('/api/example')).rejects.toMatchObject({
      status: 0,
      message: 'Không thể kết nối tới TechForum. Vui lòng thử lại.',
    })
  })

  it('says the server took too long when the request times out', async () => {
    failApi(AxiosError.ETIMEDOUT)

    const request = apiRequest('/api/example')
    await expect(request).rejects.toBeInstanceOf(ApiError)
    await expect(request).rejects.toMatchObject({
      status: 0,
      message: 'Máy chủ phản hồi quá lâu. Vui lòng thử lại sau ít phút.',
    })
  })

  it('keeps a cancelled request as a cancel, not an error to show', async () => {
    const api = mockApi({ data: { ok: true } })
    const controller = new AbortController()
    controller.abort()

    const request = apiRequest('/api/example', { signal: controller.signal })
    await expect(request).rejects.not.toBeInstanceOf(ApiError)
    await expect(request).rejects.toMatchObject({ code: AxiosError.ERR_CANCELED })
    expect(api.adapter).not.toHaveBeenCalled()
  })
})

describe('apiRequest with a login session', () => {
  it('sends the access token as a Bearer header', async () => {
    const api = mockApi({ data: { ok: true } })
    configureApiAuth({
      getAccessToken: async () => 'access-1',
      refreshAccessToken: vi.fn(),
    })

    await apiRequest('/api/example')

    expect(api.header('Authorization')).toBe('Bearer access-1')
  })

  it('sends no Authorization header when the user is signed out', async () => {
    const api = mockApi({ data: { ok: true } })
    configureApiAuth({
      getAccessToken: async () => null,
      refreshAccessToken: vi.fn(),
    })

    await apiRequest('/api/example')

    expect(api.requests[0].headers.has('Authorization')).toBe(false)
  })

  it('refreshes once after a 401 and sends the same request again with the new token', async () => {
    const api = mockApi([{ status: 401, data: { title: 'Bạn cần đăng nhập' } }, { data: { saved: true } }])
    const refreshAccessToken = vi.fn().mockResolvedValue('access-2')
    configureApiAuth({ getAccessToken: async () => 'access-1', refreshAccessToken })

    await expect(apiRequest('/api/example', {
      method: 'POST',
      data: { value: 1 },
    })).resolves.toEqual({ saved: true })

    expect(refreshAccessToken).toHaveBeenCalledTimes(1)
    expect(api.adapter).toHaveBeenCalledTimes(2)
    expect(api.header('Authorization', 0)).toBe('Bearer access-1')
    expect(api.header('Authorization', 1)).toBe('Bearer access-2')
    expect(api.json(1)).toEqual({ value: 1 })
  })

  it('throws the 401 error when the session cannot be refreshed', async () => {
    const api = mockApi({ status: 401, data: { title: 'Bạn cần đăng nhập' } })
    configureApiAuth({
      getAccessToken: async () => 'access-1',
      refreshAccessToken: vi.fn().mockResolvedValue(null),
    })

    await expect(apiRequest('/api/example')).rejects.toMatchObject({
      status: 401,
      message: 'Bạn cần đăng nhập',
    })
    expect(api.adapter).toHaveBeenCalledTimes(1)
  })

  it('does not retry more than once when the new token is also rejected', async () => {
    const api = mockApi([
      { status: 401, data: { title: 'Bạn cần đăng nhập' } },
      { status: 401, data: { title: 'Phiên đăng nhập không còn hiệu lực' } },
    ])
    const refreshAccessToken = vi.fn().mockResolvedValue('access-2')
    configureApiAuth({ getAccessToken: async () => 'access-1', refreshAccessToken })

    await expect(apiRequest('/api/example')).rejects.toMatchObject({
      status: 401,
      message: 'Phiên đăng nhập không còn hiệu lực',
    })
    expect(refreshAccessToken).toHaveBeenCalledTimes(1)
    expect(api.adapter).toHaveBeenCalledTimes(2)
  })

  it('skipAuth sends no token and never refreshes, so a wrong password is not retried', async () => {
    const api = mockApi({ status: 401, data: { title: 'Đăng nhập không thành công' } })
    const getAccessToken = vi.fn().mockResolvedValue('access-1')
    const refreshAccessToken = vi.fn()
    configureApiAuth({ getAccessToken, refreshAccessToken })

    await expect(apiRequest('/api/auth/login', {
      method: 'POST',
      data: {},
      skipAuth: true,
    })).rejects.toMatchObject({ status: 401 })

    expect(getAccessToken).not.toHaveBeenCalled()
    expect(refreshAccessToken).not.toHaveBeenCalled()
    expect(api.requests[0].headers.has('Authorization')).toBe(false)
    expect(api.adapter).toHaveBeenCalledTimes(1)
  })
})

describe('getApiBaseUrl', () => {
  it('uses the API of the developer machine when nothing is set', () => {
    expect(getApiBaseUrl(undefined)).toBe('http://localhost:5045')
    expect(getApiBaseUrl('')).toBe('http://localhost:5045')
  })

  it('keeps a full address, without the last slash', () => {
    expect(getApiBaseUrl('https://api.example.com/')).toBe('https://api.example.com')
  })

  it('gives an empty base for "/", so requests go to the same address as the site (behind nginx)', () => {
    expect(getApiBaseUrl('/')).toBe('')
  })
})
