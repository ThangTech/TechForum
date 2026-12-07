import { useState } from 'react'
import { useAuth } from '../../auth/hooks/authState'
import { openAuthDialog } from '../../auth/store/authDialogStore'
import { usePublicProfile, useToggleFollow } from '../../members/hooks/profiles'
import i18n from '../../../shared/i18n/i18n'

// Thẻ tác giả ở cột phải trang đọc bài: hồ sơ công khai của tác giả và nút theo dõi (khách được mời đăng nhập).
// Dùng chung cache với trang hồ sơ, nên theo dõi ở đây thì trang hồ sơ cũng cập nhật.
export const useAuthorCard = (authorId: string) => {
  const { user } = useAuth()
  const profileQuery = usePublicProfile(authorId, authorId !== '')
  const followMutation = useToggleFollow(authorId)
  const [followError, setFollowError] = useState<string | null>(null)
  const profile = profileQuery.data ?? null

  const toggleFollow = async () => {
    if (!profile || followMutation.isPending) return
    if (!user) {
      openAuthDialog()
      return
    }
    setFollowError(null)
    try {
      await followMutation.mutateAsync(profile.isFollowedByViewer)
    } catch (error) {
      setFollowError(error instanceof Error ? error.message : i18n.t('topics:author.followError'))
    }
  }

  return {
    profile,
    isOwnProfile: user?.id === authorId,
    follow: { toggle: toggleFollow, isBusy: followMutation.isPending, error: followError },
  }
}
