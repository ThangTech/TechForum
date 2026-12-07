import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import background from '../../../assets/background.png'
import { FormTextField } from '../../../shared/components/FormTextField'
import { AuthPageLayout } from '../components/AuthPageLayout'
import { useForgotPasswordPage } from '../hooks/usePasswordRecovery'
import { useTranslation } from 'react-i18next'

export const ForgotPasswordPage = () => {
  const { t } = useTranslation('auth')
  const view = useForgotPasswordPage()

  return (
    <AuthPageLayout
      image={background}
      title={t('forgot.title')}
      description={t('forgot.description')}
    >
      <form className="auth-form" onSubmit={view.submit}>
        <div>
          <p className="eyebrow">{t('forgot.eyebrow')}</p>
          <h1>{t('forgot.heading')}</h1>
          <p className="auth-form__lead">
            {t('forgot.lead')}
          </p>
        </div>
        {view.error && <div className="form-alert" role="alert">{view.error}</div>}
        {view.message && <Alert role="status" severity="success">{view.message}</Alert>}
        <FormTextField
          autoComplete="email"
          control={view.control}
          label={t('fields.email')}
          name="email"
          required
          rules={{ required: t('fields.emailRequired') }}
          type="email"
        />
        <Button loading={view.isSubmitting} type="submit" variant="contained" fullWidth>{t('forgot.submit')}</Button>
        <p className="auth-form__switch">
          <Link to={appRoutes.login}>{t('forgot.back')}</Link>
        </p>
      </form>
    </AuthPageLayout>
  )
}
