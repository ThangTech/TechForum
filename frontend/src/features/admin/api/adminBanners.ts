import { ApiError, apiRequest, UPLOAD_TIMEOUT_MS } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import type { AdminBanner, SaveBannerInput } from '../types/adminBanners'

const isNullableString = (value: unknown) => value === null || typeof value === 'string'

const isAdminBanner = (value: unknown): value is AdminBanner =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.title === 'string' &&
  typeof value.imageUrl === 'string' &&
  isNullableString(value.linkUrl) &&
  typeof value.displayOrder === 'number' &&
  typeof value.isActive === 'boolean' &&
  isNullableString(value.startsAtUtc) &&
  isNullableString(value.endsAtUtc) &&
  typeof value.createdAtUtc === 'string'

const parseBanner = (data: unknown): AdminBanner => {
  if (!isAdminBanner(data)) throw new ApiError(500, 'Dữ liệu banner từ API không đúng định dạng.')
  return data
}

export const getAdminBanners = async (signal?: AbortSignal): Promise<AdminBanner[]> => {
  const data: unknown = await apiRequest('/api/admin/banners', { signal })
  if (!Array.isArray(data) || !data.every(isAdminBanner)) {
    throw new ApiError(500, 'Danh sách banner từ API không đúng định dạng.')
  }
  return data
}

export const createAdminBanner = async (input: SaveBannerInput): Promise<AdminBanner> =>
  parseBanner(await apiRequest('/api/admin/banners', { method: 'POST', data: input }))

export const updateAdminBanner = async (id: string, input: SaveBannerInput): Promise<AdminBanner> =>
  parseBanner(await apiRequest(`/api/admin/banners/${id}`, { method: 'PUT', data: input }))

export const setAdminBannerActive = async (id: string, isActive: boolean): Promise<AdminBanner> =>
  parseBanner(await apiRequest(`/api/admin/banners/${id}/active`, {
    method: 'PUT',
    data: { isActive },
  }))

export const deleteAdminBanner = (id: string) =>
  apiRequest<void>(`/api/admin/banners/${id}`, { method: 'DELETE' })

// Uploads the picture of a banner. The answer holds the address to put in the banner form.
export const uploadAdminBannerImage = async (file: File): Promise<string> => {
  const form = new FormData()
  form.append('file', file)
  const data: unknown = await apiRequest('/api/admin/banners/image', { method: 'POST', data: form, timeout: UPLOAD_TIMEOUT_MS })
  if (!isRecord(data) || typeof data.imageUrl !== 'string') {
    throw new ApiError(500, 'API tải ảnh banner trả về dữ liệu không đúng định dạng.')
  }
  return data.imageUrl
}
