import Alert from '@mui/material/Alert'
import CircularProgress from '@mui/material/CircularProgress'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import background from '../../../assets/background.png'
import { AuthPageLayout } from '../components/AuthPageLayout'
import { useVerifyEmailPage } from '../hooks/useEmailVerification'
import { useTranslation } from 'react-i18next'

export const VerifyEmailPage = () => {
  const { t } = useTranslation('auth')
  const view = useVerifyEmailPage()

  return (
    <AuthPageLayout
      image={background}
      title={t('verify.title')}
      description={t('verify.description')}
    >
      <meta name="referrer" content="no-referrer" />
      <div className="auth-form">
        <div>
          <p className="eyebrow">{t('verify.eyebrow')}</p>
          <h1>{t('verify.title')}</h1>
        </div>
        {view.status === 'checking' && (
          <Stack direction="row" spacing={1.5} sx={{ alignItems: 'center' }} role="status">
            <CircularProgress size={20} />
            <span>{t('verify.checking')}</span>
          </Stack>
        )}
        {view.status === 'verified' && (
          <Alert role="status" severity="success">{t('verify.verified')}</Alert>
        )}
        {view.status === 'failed' && <Alert role="alert" severity="error">{view.error}</Alert>}
        {view.status === 'invalid-link' && (
          <Alert role="alert" severity="error">{t('verify.invalidLink')}</Alert>
        )}
        {view.status !== 'checking' && (
          <MuiLink component={Link} sx={{ fontWeight: 600 }} to={view.isSignedIn ? '/' : appRoutes.login} underline="always">
            {view.isSignedIn ? t('verify.home') : t('signIn')}
          </MuiLink>
        )}
      </div>
    </AuthPageLayout>
  )
}
