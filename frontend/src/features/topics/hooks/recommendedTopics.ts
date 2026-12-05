import { useInfiniteQuery } from '@tanstack/react-query'
import { getTopics } from '../api/topics'
import { topicKeys } from './topics'

const PAGE_SIZE = 10

// Danh sách "Có thể bạn quan tâm" cuối trang đọc bài: các bài nổi bật, mỗi lần bấm "Xem thêm" tải thêm 10 bài.
// Nằm dưới topicKeys.lists nên tự làm mới khi có bài được đăng, sửa hoặc xóa.
export const useRecommendedTopics = (currentTopicId: string) => {
  const query = useInfiniteQuery({
    queryKey: [...topicKeys.lists, 'recommended'] as const,
    queryFn: ({ pageParam, signal }) => getTopics({ sort: 'hot', page: pageParam, pageSize: PAGE_SIZE }, signal),
    initialPageParam: 1,
    getNextPageParam: (lastPage) => (lastPage.page < lastPage.totalPages ? lastPage.page + 1 : undefined),
  })

  // Bỏ chính bài đang đọc, và bài trùng khi danh sách đổi thứ tự giữa hai lần tải.
  const seen = new Set<string>([currentTopicId])
  const items = (query.data?.pages ?? []).flatMap((page) => page.items).filter((topic) => {
    if (seen.has(topic.id)) return false
    seen.add(topic.id)
    return true
  })

  return {
    items,
    isLoading: query.isPending,
    error: query.error,
    hasMore: query.hasNextPage,
    isLoadingMore: query.isFetchingNextPage,
    loadMore: () => void query.fetchNextPage(),
    retry: () => void query.refetch(),
  }
}
