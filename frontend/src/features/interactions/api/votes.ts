import { ApiError, apiRequest } from '../../../shared/api/client'
import type { VoteState } from '../types/votes'
import i18n from '../../../shared/i18n/i18n'

export const parseVoteState = (data: unknown): VoteState => {
  if (
    typeof data !== 'object' || data === null ||
    typeof (data as Record<string, unknown>).score !== 'number' ||
    typeof (data as Record<string, unknown>).myVote !== 'number'
  ) {
    throw new ApiError(500, i18n.t('interactions:errors.vote'))
  }
  const { score, myVote, scoreHidden } = data as VoteState
  return { score, myVote, scoreHidden: scoreHidden === true }
}

export const getTopicVote = async (topicId: string, signal?: AbortSignal): Promise<VoteState> =>
  parseVoteState(await apiRequest(`/api/topics/${topicId}/vote`, { signal }))

// value: 1 = upvote, -1 = downvote, 0 = take the vote back.
export const setTopicVote = async (topicId: string, value: number): Promise<VoteState> =>
  parseVoteState(await apiRequest(`/api/topics/${topicId}/vote`, { method: 'PUT', data: { value } }))

export const setAnswerVote = async (topicId: string, answerId: string, value: number): Promise<VoteState> =>
  parseVoteState(await apiRequest(`/api/topics/${topicId}/answers/${answerId}/vote`, { method: 'PUT', data: { value } }))
