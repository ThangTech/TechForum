import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { useAuth } from '../../auth/hooks/authState'
import { userKey, useUserScope } from '../../auth/hooks/userScope'
import { openAuthDialog } from '../../auth/store/authDialogStore'
import { getAuthorSuggestions } from '../api/authorSuggestions'
import { pickSuggestionGroup } from '../utils/suggestionGroups'
import { useToggleFollow } from './profiles'
import i18n from '../../../shared/i18n/i18n'

const suggestionLimit = 12
const groupSize = 3

// Gợi ý khác nhau theo người xem nên lưu theo từng tài khoản (khách dùng chung một bản).
export const useAuthorSuggestions = () => {
  const { scope, isReady } = useUserScope()

  return useQuery({
    queryKey: userKey(scope, 'author-suggestions'),
    queryFn: ({ signal }) => getAuthorSuggestions(suggestionLimit, signal),
    enabled: isReady,
  })
}

// Khối "Tác giả nên theo dõi": mỗi lần hiện 3 người, nút "Đổi" sang nhóm khác. Người vừa theo dõi vẫn ở lại trong
// danh sách với nút "Đang theo dõi" để bấm lại được; lần tải sau backend sẽ không gợi ý họ nữa.
export const useAuthorSuggestionsPanel = () => {
  const query = useAuthorSuggestions()
  const [round, setRound] = useState(0)
  const [followedIds, setFollowedIds] = useState<ReadonlySet<string>>(new Set())
  const items = query.data ?? []

  const setFollowing = (authorId: string, isFollowing: boolean) => {
    setFollowedIds((current) => {
      const next = new Set(current)
      if (isFollowing) next.add(authorId)
      else next.delete(authorId)
      return next
    })
  }

  return {
    visible: pickSuggestionGroup(items, round, groupSize),
    canShowOthers: items.length > groupSize,
    showOthers: () => setRound((current) => current + 1),
    isFollowing: (authorId: string) => followedIds.has(authorId),
    setFollowing,
    isLoading: isInitialLoading(query),
    isEmpty: query.data !== undefined && items.length === 0,
    error: getErrorMessage(query.error),
    retry: () => void query.refetch(),
  }
}

// Nút Theo dõi của một tác giả trong khối gợi ý; khách bấm thì mở hộp đăng nhập.
export const useSuggestedAuthorFollow = (
  authorId: string,
  isFollowing: boolean,
  onChange: (authorId: string, isFollowing: boolean) => void,
) => {
  const { user } = useAuth()
  const mutation = useToggleFollow(authorId)
  const [error, setError] = useState<string | null>(null)

  const toggle = async () => {
    if (mutation.isPending) return
    if (!user) {
      openAuthDialog()
      return
    }
    setError(null)
    try {
      const status = await mutation.mutateAsync(isFollowing)
      onChange(authorId, status.isFollowing)
    } catch (caught) {
      setError(caught instanceof Error ? caught.message : i18n.t('members:suggestions.followError'))
    }
  }

  return { toggle, isBusy: mutation.isPending, error }
}
