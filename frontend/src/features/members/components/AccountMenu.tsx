import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { ActionMenu, type ActionMenuItem } from '../../../shared/components/ActionMenu'
import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { ApiError } from '../../../shared/api/client'
import { useAuth } from '../../auth/hooks/authState'
import { appRoutes } from '../../../app/appRoutes'
import { UserAvatar } from './UserAvatar'
import { useTranslation } from 'react-i18next'

export const AccountMenu = () => {
  const { t } = useTranslation('members')
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [isLoggingOut, setIsLoggingOut] = useState(false)
  const [error, setError] = useState<string | null>(null)

  if (!user) return null

  const handleLogout = async () => {
    if (isLoggingOut) return
    setIsLoggingOut(true)
    setError(null)
    try {
      await logout()
      navigate(appRoutes.home, { replace: true })
    } catch (requestError) {
      setError(requestError instanceof ApiError ? requestError.message : t('menu.logoutError'))
    } finally {
      setIsLoggingOut(false)
    }
  }

  const items: ActionMenuItem[] = [
    { id: 'profile', label: t('menu.profile'), onClick: () => navigate(appRoutes.member(user.id)) },
    { id: 'account', label: t('menu.account'), onClick: () => navigate(appRoutes.account) },
    { id: 'content', label: t('menu.content'), onClick: () => navigate(appRoutes.myTopics) },
    { id: 'creator', label: t('menu.creator'), onClick: () => navigate(appRoutes.creator) },
    { id: 'saved', label: t('menu.saved'), onClick: () => navigate(appRoutes.saved) },
    { id: 'activity', label: t('menu.activity'), onClick: () => navigate(appRoutes.activity) },
    { id: 'reports', label: t('menu.reports'), onClick: () => navigate(appRoutes.myReports) },
    { id: 'write', label: t('menu.write'), onClick: () => navigate(appRoutes.write) },
    ...(user.roles.includes('Administrator')
      ? [
          { id: 'admin-overview', label: t('menu.adminOverview'), onClick: () => navigate(appRoutes.adminOverview) },
          { id: 'admin-reports', label: t('menu.adminReports'), onClick: () => navigate(appRoutes.adminReports) },
          { id: 'admin-categories', label: t('menu.adminCategories'), onClick: () => navigate(appRoutes.adminCategories) },
          { id: 'admin-tags', label: t('menu.adminTags'), onClick: () => navigate(appRoutes.adminTags) },
          { id: 'admin-accounts', label: t('menu.adminAccounts'), onClick: () => navigate(appRoutes.adminAccounts) },
          { id: 'admin-topics', label: t('menu.adminTopics'), onClick: () => navigate(appRoutes.adminTopics) },
        ]
      : []),
    { type: 'divider' },
    {
      id: 'logout',
      label: isLoggingOut ? t('menu.loggingOut') : t('menu.logout'),
      isDisabled: isLoggingOut,
      onClick: () => void handleLogout(),
      variant: 'destructive',
    },
  ]

  return (
    <Stack sx={{ alignItems: 'flex-end', gap: 0.5 }}>
      <ActionMenu
        icon={<UserAvatar avatarUrl={user.avatarUrl} displayName={user.displayName} />}
        isIconOnly
        items={items}
        label={t('menu.label', { name: user.displayName })}
        menuWidth={220}
      />
      {error && <Typography color="error" component="span" role="alert" sx={{ maxWidth: 224, textAlign: 'right', fontSize: '0.75rem' }}>{error}</Typography>}
    </Stack>
  )
}
