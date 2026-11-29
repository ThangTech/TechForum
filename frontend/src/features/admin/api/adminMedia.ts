import { ApiError, apiRequest } from '../../../shared/api/client'
import { hasPaging, isRecord } from '../../../shared/api/guards'
import type { PendingMedia, PendingMediaPage } from '../types/adminMedia'

const isPendingMedia = (value: unknown): value is PendingMedia =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.url === 'string' &&
  typeof value.contentType === 'string' &&
  typeof value.length === 'number' &&
  typeof value.createdAtUtc === 'string' &&
  (value.autoReviewNote === null || typeof value.autoReviewNote === 'string') &&
  isRecord(value.uploader) && typeof value.uploader.id === 'string' && typeof value.uploader.displayName === 'string' &&
  isRecord(value.topic) && typeof value.topic.id === 'string' && typeof value.topic.title === 'string' &&
  typeof value.topic.isAwaitingReview === 'boolean'

export const getPendingMedia = async (page: number, pageSize: number, signal?: AbortSignal): Promise<PendingMediaPage> => {
  const data: unknown = await apiRequest(`/api/admin/media/pending?page=${page}&pageSize=${pageSize}`, { signal })
  if (!isRecord(data) || !Array.isArray(data.items) || !data.items.every(isPendingMedia) || !hasPaging(data)) {
    throw new ApiError(500, 'Danh sách video chờ duyệt từ API không đúng định dạng.')
  }
  return data as unknown as PendingMediaPage
}

export const approveMedia = (id: string) =>
  apiRequest<void>(`/api/admin/media/${id}/approve`, { method: 'POST' })

export const rejectMedia = (id: string, reason: string) =>
  apiRequest<void>(`/api/admin/media/${id}/reject`, { method: 'POST', body: JSON.stringify({ reason }) })
