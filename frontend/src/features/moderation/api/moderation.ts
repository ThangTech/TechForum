import { ApiError, apiRequest } from '../../../shared/api/client'
import type { ContentCheckInput, ContentCheckResult } from '../types/moderation'
import i18n from '../../../shared/i18n/i18n'

const isNullableString = (value: unknown): value is string | null => value === null || typeof value === 'string'

const isContentCheckResult = (value: unknown): value is ContentCheckResult =>
  typeof value === 'object' && value !== null &&
  typeof (value as Record<string, unknown>).hasProfanity === 'boolean' &&
  isNullableString((value as Record<string, unknown>).title) &&
  isNullableString((value as Record<string, unknown>).summary) &&
  isNullableString((value as Record<string, unknown>).bodyHtml)

// The list of banned words stays on the server: the page only asks what would change.
export const checkContent = async (input: ContentCheckInput, signal?: AbortSignal): Promise<ContentCheckResult> => {
  const data: unknown = await apiRequest('/api/moderation/check', {
    method: 'POST',
    data: input,
    signal,
  })
  if (!isContentCheckResult(data)) throw new ApiError(500, i18n.t('topics:errors.contentCheck'))
  return data
}
