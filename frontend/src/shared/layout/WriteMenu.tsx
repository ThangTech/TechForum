import { ActionMenu, type ActionMenuItem } from '../components/ActionMenu'
import { useTranslation } from 'react-i18next'
import { useNavigate } from 'react-router-dom'
import { appRoutes } from '../../app/appRoutes'
import { useAuth } from '../../features/auth/hooks/authState'
import { openAuthDialog } from '../../features/auth/store/authDialogStore'

const PenIcon = () => (
  <svg aria-hidden="true" fill="none" height="18" viewBox="0 0 24 24" width="18">
    <path d="M4 20h4l11-11a2.8 2.8 0 0 0-4-4L4 16v4Z" stroke="currentColor" strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" />
    <path d="m13.5 6.5 4 4" stroke="currentColor" strokeWidth="2" />
  </svg>
)

export const WriteMenu = () => {
  const { t } = useTranslation('layout')
  const navigate = useNavigate()
  const { user } = useAuth()
  // Khách được mời đăng nhập trước, rồi mới tới trang viết hoặc bản nháp.
  const open = (path: string) => {
    if (!user) {
      openAuthDialog()
      return
    }
    navigate(path)
  }
  const items: ActionMenuItem[] = [
    { id: 'article', label: t('write.article'), onClick: () => open(`${appRoutes.write}?type=article`) },
    { id: 'question', label: t('write.question'), onClick: () => open(`${appRoutes.write}?type=question`) },
    { type: 'divider' },
    { id: 'drafts', label: t('write.drafts'), onClick: () => open(appRoutes.myDrafts) },
  ]

  return (
    <span data-tour="write" title={t('write.title')}>
      <ActionMenu icon={<PenIcon />} items={items} label={t('write.button')} menuWidth={180} />
    </span>
  )
}
