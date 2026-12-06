import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getAuthorRanking, getTopicRanking } from '../api/rankings'
import type { RankingPeriod } from '../types/rankings'

export const rankingKeys = {
  all: ['rankings'] as const,
  topics: (period: RankingPeriod, categoryId: string | undefined, limit: number) =>
    [...rankingKeys.all, 'topics', period, categoryId ?? 'all', limit] as const,
  authors: (period: RankingPeriod, limit: number) => [...rankingKeys.all, 'authors', period, limit] as const,
}

// Đổi khoảng thời gian hay chuyên mục thì vẫn giữ bảng cũ trên màn hình tới khi bảng mới về, để trang không nháy.
export const useTopicRanking = (period: RankingPeriod, categoryId: string | undefined, limit: number) =>
  useQuery({
    queryKey: rankingKeys.topics(period, categoryId, limit),
    queryFn: ({ signal }) => getTopicRanking({ period, categoryId, limit }, signal),
    placeholderData: keepPreviousData,
  })

export const useAuthorRanking = (period: RankingPeriod, limit: number) =>
  useQuery({
    queryKey: rankingKeys.authors(period, limit),
    queryFn: ({ signal }) => getAuthorRanking({ period, limit }, signal),
    placeholderData: keepPreviousData,
  })
