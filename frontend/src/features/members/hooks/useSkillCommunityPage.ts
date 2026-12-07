import { useParams } from 'react-router-dom'
import { ApiError } from '../../../shared/api/client'
import { useListParams } from '../../../shared/hooks/useListParams'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { isGuid } from '../../../shared/utils/ids'
import { useSkillCommunity } from './skills'
import i18n from '../../../shared/i18n/i18n'

// The community of one skill (tag): the skill and the members who chose it, page by page.
export const useSkillCommunityPage = () => {
  const { tagId = '' } = useParams()
  const id = tagId.toLowerCase()
  const isValidId = isGuid(id)
  const list = useListParams()
  const communityQuery = useSkillCommunity(id, list.page, isValidId)
  const requestError = communityQuery.error
  const isNotFound = !isValidId || (requestError instanceof ApiError && requestError.status === 404)
  const error = requestError instanceof ApiError && requestError.status === 404
    ? i18n.t('members:skill.notFound')
    : getErrorMessage(requestError, i18n.t('members:skill.loadError'))

  return {
    isValidId,
    notFoundTitle: isNotFound ? i18n.t('members:skill.notFoundTitle') : null,
    data: communityQuery.data ?? null,
    visibleError: isValidId ? error : i18n.t('members:skill.invalidId'),
    visibleLoading: isValidId && isInitialLoading(communityQuery),
    retry: () => void communityQuery.refetch(),
    changePage: list.changePage,
  }
}
