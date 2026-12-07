import Button from '@mui/material/Button'
import { Link, Navigate } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import background from '../../../assets/background.png'
import { FormTextField } from '../../../shared/components/FormTextField'
import { AuthPageLayout } from '../components/AuthPageLayout'
import { GoogleSignInButton } from '../components/GoogleSignInButton'
import { useRegisterPage } from '../hooks/useRegisterPage'
import { createAuthUrl } from '../utils/returnUrl'
import { Trans, useTranslation } from 'react-i18next'

export const RegisterPage = () => {
  const { t } = useTranslation('auth')
  const view = useRegisterPage()

  if (view.isSignedIn) {
    return <Navigate to={view.returnUrl} replace />
  }

  return (
    <AuthPageLayout
      image={background}
      title={t('signup.title')}
      description={t('signup.description')}
    >
      <form className="auth-form" onSubmit={view.submit} noValidate>
        <div>
          <p className="eyebrow">{t('register')}</p>
          <h1>{t('signup.heading')}</h1>
          <p className="auth-form__lead">{t('signup.lead')}</p>
        </div>

        {view.generalError && <div className="form-alert" role="alert">{view.generalError}</div>}

        <FormTextField
          autoComplete="name"
          control={view.control}
          label={t('signup.displayName')}
          name="displayName"
          required
          rules={{ required: t('signup.displayNameRequired') }}
          serverError={view.fieldError('displayName')}
        />
        <FormTextField
          autoComplete="email"
          control={view.control}
          label={t('fields.email')}
          name="email"
          required
          rules={{ required: t('fields.emailRequired') }}
          serverError={view.fieldError('email')}
          type="email"
        />
        <FormTextField
          autoComplete="new-password"
          control={view.control}
          label={t('fields.password')}
          name="password"
          required
          hint={t('signup.passwordHint')}
          rules={{
            required: t('fields.passwordRequired'),
            // Cùng quy tắc với API, để báo lỗi ngay thay vì phải gửi rồi mới biết.
            validate: (value: string) => {
              if (value.length < 8 || value.length > 128) return t('signup.passwordLength')
              if (!/[A-Z]/.test(value)) return t('signup.passwordUpper')
              if (!/[a-z]/.test(value)) return t('signup.passwordLower')
              if (!/\d/.test(value)) return t('signup.passwordDigit')
              if (!/[^A-Za-z0-9]/.test(value)) return t('signup.passwordSpecial')
              return true
            },
          }}
          serverError={view.fieldError('password')}
          type="password"
        />
        <FormTextField
          autoComplete="new-password"
          control={view.control}
          label={t('signup.confirm')}
          name="confirmPassword"
          required
          rules={{
            required: t('fields.repeatRequired'),
            validate: (value, values) => value === values.password || t('signup.mismatch'),
          }}
          type="password"
        />
        <Button loading={view.isSubmitting} type="submit" variant="contained" fullWidth>{t('signup.submit')}</Button>
        <GoogleSignInButton text="signup_with" onCredential={view.signInWithGoogle} />

        <p className="auth-form__legal">
          <Trans
            components={{ terms: <Link to={appRoutes.terms} />, privacy: <Link to={appRoutes.privacy} /> }}
            i18nKey="signup.legal"
            t={t}
          />
        </p>

        <p className="auth-form__switch">
          {t('signup.hasAccount')}{' '}
          <Link to={createAuthUrl(appRoutes.login, view.returnUrl)}>{t('signIn')}</Link>
        </p>
      </form>
    </AuthPageLayout>
  )
}
