import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import { useLocation, useNavigate } from 'react-router-dom'
import { createAuthUrl } from '../utils/returnUrl'
import { appRoutes } from '../../../app/appRoutes'
import { useTranslation } from 'react-i18next'

interface AuthRequiredDialogProps {
  isOpen: boolean
  onClose: () => void
}

export const AuthRequiredDialog = ({ isOpen, onClose }: AuthRequiredDialogProps) => {
  const { t } = useTranslation('auth')
  const location = useLocation()
  const navigate = useNavigate()
  const returnUrl = `${location.pathname}${location.search}${location.hash}`

  const goTo = (path: '/login' | '/register') => {
    navigate(createAuthUrl(path, returnUrl))
  }

  return (
    <Dialog open={isOpen} onClose={() => onClose()} maxWidth={false} slotProps={{ paper: { 'aria-label': t('required.label'), sx: { width: 440, maxWidth: 'calc(100% - 32px)' } } }}>
      <div className="auth-dialog">
        <p className="eyebrow">{t('required.eyebrow')}</p>
        <h2>{t('required.title')}</h2>
        <p>
          {t('required.text')}
        </p>
        <div className="auth-dialog__actions">
          <Button variant="contained" onClick={() => goTo(appRoutes.login)}>{t('signIn')}</Button>
          <Button variant="outlined" onClick={() => goTo(appRoutes.register)}>{t('register')}</Button>
          <Button variant="text" onClick={onClose}>{t('required.later')}</Button>
        </div>
      </div>
    </Dialog>
  )
}
