import Typography from '@mui/material/Typography'
import { useState, type ReactNode } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { AuthRequiredDialog } from './AuthRequiredDialog'
import { PageShell } from '../../../shared/components/PageShell'
import { Panel } from '../../../shared/components/Panel'
import { useAuth } from '../hooks/authState'
import { useTranslation } from 'react-i18next'

interface ProtectedRouteProps {
  children: ReactNode
  requiredRole?: string
}

export const ProtectedRoute = ({ children, requiredRole }: ProtectedRouteProps) => {
  const { t } = useTranslation('auth')
  const { user, isLoading } = useAuth()
  const navigate = useNavigate()
  const [isDialogOpen, setIsDialogOpen] = useState(true)

  if (isLoading) {
    return <div className="route-status" role="status">{t('route.checking')}</div>
  }

  if (user && (!requiredRole || user.roles.includes(requiredRole))) {
    return children
  }

  if (user) {
    return (
      <PageShell maxWidth={1240}>
        <Panel sx={{ p: 4, textAlign: 'center' }} tone="warning">
          <Typography component="h1" sx={{ color: 'var(--color-heading)', fontSize: '1.25rem', fontWeight: 800 }}>{t('route.forbiddenTitle')}</Typography>
          <Typography color="text.secondary" sx={{ mt: 1 }} variant="body2">{t('route.forbiddenText')}</Typography>
        </Panel>
      </PageShell>
    )
  }

  if (!isDialogOpen) {
    return <Navigate to="/" replace />
  }

  return (
    <div className="route-status">
      <p>{t('route.membersOnly')}</p>
      <AuthRequiredDialog
        isOpen
        onClose={() => {
          setIsDialogOpen(false)
          navigate('/', { replace: true })
        }}
      />
    </div>
  )
}
