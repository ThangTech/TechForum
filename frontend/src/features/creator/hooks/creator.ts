import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getCreatorOverview, getCreatorTopics } from '../api/creator'
import { useUserScope, userKey } from '../../auth/hooks/userScope'
import type { CreatorRange, CreatorTopicFilters } from '../types/creator'

export const creatorKeys = {
  overview: (scope: string, days: CreatorRange) => userKey(scope, 'creator', 'overview', days),
  topics: (scope: string, filters: CreatorTopicFilters) => userKey(scope, 'creator', 'topics', filters),
}

// Đổi khoảng ngày thì giữ số cũ trên màn hình tới khi số mới về, để trang không nháy.
export const useCreatorOverview = (days: CreatorRange) => {
  const { scope, isReady, isSignedIn } = useUserScope()

  return useQuery({
    queryKey: creatorKeys.overview(scope, days),
    queryFn: ({ signal }) => getCreatorOverview(days, signal),
    enabled: isReady && isSignedIn,
    placeholderData: keepPreviousData,
  })
}

export const useCreatorTopics = (filters: CreatorTopicFilters) => {
  const { scope, isReady, isSignedIn } = useUserScope()

  return useQuery({
    queryKey: creatorKeys.topics(scope, filters),
    queryFn: ({ signal }) => getCreatorTopics(filters, signal),
    enabled: isReady && isSignedIn,
    placeholderData: keepPreviousData,
  })
}
