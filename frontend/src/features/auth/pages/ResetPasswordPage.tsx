import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import background from '../../../assets/background.png'
import { FormTextField } from '../../../shared/components/FormTextField'
import { AuthPageLayout } from '../components/AuthPageLayout'
import { useResetPasswordPage } from '../hooks/usePasswordRecovery'
import { isStrongPassword } from '../utils/passwordRules'
import { useTranslation } from 'react-i18next'

export const ResetPasswordPage = () => {
  const { t } = useTranslation('auth')
  const view = useResetPasswordPage()

  return (
    <AuthPageLayout
      image={background}
      title={t('reset.title')}
      description={t('reset.description')}
    >
      <meta name="referrer" content="no-referrer" />
      <div className="auth-form">
        <div>
          <p className="eyebrow">{t('forgot.eyebrow')}</p>
          <h1>{t('reset.heading')}</h1>
        </div>
        {view.isComplete ? (
          <>
            <Alert role="status" severity="success">
              {t('reset.done')}
            </Alert>
            <MuiLink component={Link} sx={{ fontWeight: 600 }} to={appRoutes.login} underline="always">
              {t('signIn')}
            </MuiLink>
          </>
        ) : !view.hasValidLink ? (
          <div role="alert">
            <p>{t('reset.invalidLink')}</p>
            <MuiLink component={Link} sx={{ fontWeight: 600 }} to={appRoutes.forgotPassword} underline="always">
              {t('reset.requestNew')}
            </MuiLink>
          </div>
        ) : (
          <Stack component="form" noValidate onSubmit={view.submit} spacing={2.5}>
            <Typography color="text.secondary" sx={{ wordBreak: 'break-all' }} variant="body2">{t('reset.account', { email: view.email })}</Typography>
            <Typography color="text.secondary" variant="body2">{t('reset.rule')}</Typography>
            {view.error && <div className="form-alert" role="alert">{view.error}</div>}
            <FormTextField
              autoComplete="new-password"
              control={view.control}
              label={t('reset.newPassword')}
              name="password"
              required
              rules={{
                required: t('reset.newPasswordRequired'),
                validate: (value) => isStrongPassword(value) || t('reset.rule'),
              }}
              type="password"
            />
            <FormTextField
              autoComplete="new-password"
              control={view.control}
              label={t('reset.repeat')}
              name="confirmation"
              required
              rules={{
                required: t('fields.repeatRequired'),
                validate: (value, values) => value === values.password || t('reset.mismatch'),
              }}
              type="password"
            />
            <Button loading={view.isSubmitting} type="submit" variant="contained" fullWidth>{t('reset.submit')}</Button>
            <MuiLink component={Link} sx={{ fontSize: '0.875rem', fontWeight: 600 }} to={appRoutes.forgotPassword} underline="always">
              {t('reset.requestNew')}
            </MuiLink>
          </Stack>
        )}
      </div>
    </AuthPageLayout>
  )
}
