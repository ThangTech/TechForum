import { ApiError, apiRequest } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import i18n from '../../../shared/i18n/i18n'
import type { MyMute } from '../types/myMute'

const isMyMute = (value: unknown): value is MyMute =>
  isRecord(value) &&
  typeof value.reason === 'string' &&
  (value.expiresAtUtc === null || typeof value.expiresAtUtc === 'string')

// API trả 204 (không có nội dung) khi thành viên không bị cấm đăng bài.
export const getMyMute = async (signal?: AbortSignal): Promise<MyMute | null> => {
  const data: unknown = await apiRequest('/api/punishments/my-mute', { signal })
  if (data === undefined) return null
  if (!isMyMute(data)) throw new ApiError(500, i18n.t('common:errors.network'))
  return data
}
