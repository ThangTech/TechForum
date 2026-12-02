import { ApiError, apiRequest } from '../../../shared/api/client'
import type { TopicEngagement } from '../types/engagements'

const parseEngagement = (data: unknown): TopicEngagement => {
  if (typeof data !== 'object' || data === null ||
      typeof (data as Record<string, unknown>).viewCount !== 'number' ||
      typeof (data as Record<string, unknown>).shareCount !== 'number') {
    throw new ApiError(500, 'Số liệu tương tác từ API không đúng định dạng.')
  }
  return data as TopicEngagement
}

// API chỉ nhận lượt xem (202) rồi ghi gộp sau, để khách đọc bài không đánh thức database; số lượt xem cập nhật chậm.
export const recordTopicView = async (topicId: string, signal?: AbortSignal): Promise<void> => {
  await apiRequest<void>(`/api/topics/${topicId}/view`, { method: 'POST', signal })
}

export const recordTopicShare = async (topicId: string): Promise<TopicEngagement> =>
  parseEngagement(await apiRequest(`/api/topics/${topicId}/share`, { method: 'POST' }))
