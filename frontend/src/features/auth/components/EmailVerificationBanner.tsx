import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import { useEmailVerificationBanner } from '../hooks/useEmailVerification'
import { useTranslation } from 'react-i18next'

export const EmailVerificationBanner = () => {
  const { t } = useTranslation('auth')
  const view = useEmailVerificationBanner()
  if (!view.isVisible) return null

  return (
    <Alert
      severity="warning"
      role="status"
      sx={{ borderRadius: 0, alignItems: 'center' }}
      action={<Button color="inherit" loading={view.isSending} onClick={() => void view.resend()} size="small">{t('verification.resend')}</Button>}
    >
      {view.message ?? view.error ?? t('verification.banner', { email: view.email })}
    </Alert>
  )
}
