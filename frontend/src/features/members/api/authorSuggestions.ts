import { ApiError, apiRequest } from '../../../shared/api/client'
import { isRecord } from '../../../shared/api/guards'
import type { AuthorSuggestion } from '../types/authorSuggestions'
import i18n from '../../../shared/i18n/i18n'

const isSuggestion = (value: unknown): value is AuthorSuggestion =>
  isRecord(value) &&
  typeof value.id === 'string' &&
  typeof value.displayName === 'string' &&
  (value.avatarUrl === null || typeof value.avatarUrl === 'string') &&
  (value.bio === null || typeof value.bio === 'string') &&
  typeof value.reputation === 'number' &&
  typeof value.followerCount === 'number' &&
  typeof value.reason === 'string'

// Thành viên đã đăng nhập nhận gợi ý theo sở thích riêng; khách nhận tác giả nổi bật.
export const getAuthorSuggestions = async (limit: number, signal?: AbortSignal): Promise<AuthorSuggestion[]> => {
  const data = await apiRequest<unknown>(`/api/author-suggestions?limit=${limit}`, { signal })
  if (!Array.isArray(data) || !data.every(isSuggestion)) {
    throw new ApiError(500, i18n.t('members:errors.suggestions'))
  }
  return data
}
