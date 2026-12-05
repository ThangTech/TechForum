import { useInfiniteQuery } from '@tanstack/react-query'
import { useSearchParams } from 'react-router-dom'
import { readChoice } from '../../../shared/utils/searchParams'
import { getTopics } from '../../topics/api/topics'
import { topicKeys } from '../../topics/hooks/topics'
import { getMemberAnswers } from '../api/profiles'
import type { PublicProfile } from '../types/profiles'

const PAGE_SIZE = 10

export type ProfileTab = 'articles' | 'questions' | 'answers'
export type ProfileSort = 'latest' | 'top'

const nextPage = (last: { page: number; totalPages: number }) => (last.page < last.totalPages ? last.page + 1 : undefined)

// Tab mặc định là tab đầu tiên có nội dung, để trang của người chỉ hỏi đáp không mở ra một tab trống.
const defaultTab = (profile: PublicProfile): ProfileTab => {
  if (profile.articleCount > 0) return 'articles'
  if (profile.questionCount > 0) return 'questions'
  if (profile.publicAnswerCount > 0) return 'answers'
  return 'articles'
}

// Các tab nội dung trên trang cá nhân: Bài viết, Câu hỏi, Câu trả lời; mới nhất hoặc nổi bật (điểm cao nhất).
// Tab và cách sắp xếp nằm trong địa chỉ (?tab=questions&sort=top). Mỗi lần "Xem thêm" tải thêm 10 mục.
export const useProfileContent = (profile: PublicProfile) => {
  const [params, setParams] = useSearchParams()
  const tab = readChoice<ProfileTab>(params.get('tab'), ['articles', 'questions', 'answers']) || defaultTab(profile)
  const sort = readChoice<ProfileSort>(params.get('sort'), ['latest', 'top']) || 'latest'
  const isAnswers = tab === 'answers'

  // Danh sách bài nằm dưới topicKeys.lists nên tự làm mới khi có bài được đăng, sửa hoặc xóa.
  const topicsQuery = useInfiniteQuery({
    queryKey: [...topicKeys.lists, 'member', profile.id, tab, sort] as const,
    queryFn: ({ pageParam, signal }) => getTopics({
      authorId: profile.id,
      type: tab === 'questions' ? 'Question' : 'Article',
      sort: sort === 'top' ? 'top' : undefined,
      page: pageParam,
      pageSize: PAGE_SIZE,
    }, signal),
    initialPageParam: 1,
    getNextPageParam: nextPage,
    enabled: !isAnswers,
  })
  const answersQuery = useInfiniteQuery({
    queryKey: ['profiles', 'answers', profile.id, sort] as const,
    queryFn: ({ pageParam, signal }) => getMemberAnswers(profile.id, { page: pageParam, pageSize: PAGE_SIZE, sort }, signal),
    initialPageParam: 1,
    getNextPageParam: nextPage,
    enabled: isAnswers,
  })
  const query = isAnswers ? answersQuery : topicsQuery

  const change = (key: 'tab' | 'sort', value: string) => {
    const next = new URLSearchParams(params)
    next.set(key, value)
    setParams(next, { replace: true, preventScrollReset: true })
  }

  return {
    tab,
    sort,
    counts: { articles: profile.articleCount, questions: profile.questionCount, answers: profile.publicAnswerCount },
    topics: isAnswers ? [] : (topicsQuery.data?.pages ?? []).flatMap((page) => page.items),
    answers: isAnswers ? (answersQuery.data?.pages ?? []).flatMap((page) => page.items) : [],
    isLoading: query.isPending,
    error: query.error,
    hasMore: query.hasNextPage,
    isLoadingMore: query.isFetchingNextPage,
    loadMore: () => void query.fetchNextPage(),
    retry: () => void query.refetch(),
    changeTab: (value: ProfileTab) => change('tab', value),
    changeSort: (value: ProfileSort) => change('sort', value),
  }
}
