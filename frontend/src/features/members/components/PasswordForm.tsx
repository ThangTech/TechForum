import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { ApiError } from '../../../shared/api/client'
import { getFieldError } from '../../../shared/api/fieldErrors'
import { FormTextField } from '../../../shared/components/FormTextField'
import { Panel } from '../../../shared/components/Panel'
import { useTranslation } from 'react-i18next'

interface PasswordFormValues {
  currentPassword: string
  newPassword: string
  confirmation: string
}

interface PasswordFormProps {
  // False: tài khoản chưa có mật khẩu (tài khoản Google), form thành "Đặt mật khẩu" và không hỏi mật khẩu hiện tại.
  hasPassword: boolean
  onSave: (currentPassword: string, newPassword: string) => Promise<void>
}

export const PasswordForm = ({ hasPassword, onSave }: PasswordFormProps) => {
  const { t } = useTranslation('members')
  const [error, setError] = useState<ApiError | null>(null)
  const [message, setMessage] = useState<string | null>(null)
  const { control, handleSubmit, reset, formState: { isSubmitting } } = useForm<PasswordFormValues>({
    defaultValues: { currentPassword: '', newPassword: '', confirmation: '' },
  })

  const submitPassword = async ({ currentPassword, newPassword }: PasswordFormValues) => {
    setError(null)
    setMessage(null)
    try {
      await onSave(currentPassword, newPassword)
      reset()
      setMessage(hasPassword ? t('password.changed') : t('password.setDone'))
    } catch (requestError) {
      setError(requestError instanceof ApiError
        ? requestError
        : new ApiError(0, hasPassword ? t('password.changeError') : t('password.setError')))
    }
  }

  const currentPasswordError = getFieldError(error, 'currentPassword')
  const newPasswordError = getFieldError(error, 'newPassword')

  return (
    <Panel component="form" noValidate onSubmit={handleSubmit(submitPassword)} sx={{ p: 3, overflow: 'visible' }}>
      <Typography component="h2" sx={{ color: 'var(--color-heading)', fontSize: '1.25rem', fontWeight: 800 }}>{hasPassword ? t('password.change') : t('password.set')}</Typography>
      <Typography color="text.secondary" sx={{ mt: 1, lineHeight: '1.5rem' }} variant="body2">
        {!hasPassword && t('password.googleOnly')}
        {t('password.rule')}
      </Typography>
      <Stack spacing={2} sx={{ mt: 2.5 }}>
        {hasPassword && (
          <FormTextField
            autoComplete="current-password"
            control={control}
            label={t('password.current')}
            name="currentPassword"
            required
            rules={{ required: t('password.currentRequired') }}
            serverError={currentPasswordError}
            type="password"
          />
        )}
        <FormTextField
          autoComplete="new-password"
          control={control}
          label={t('password.new')}
          name="newPassword"
          required
          rules={{ required: t('password.newRequired') }}
          serverError={newPasswordError}
          type="password"
        />
        <FormTextField
          autoComplete="new-password"
          control={control}
          label={t('password.confirm')}
          name="confirmation"
          required
          rules={{
            required: t('password.confirmRequired'),
            validate: (value, values) => value === values.newPassword || t('password.mismatch'),
          }}
          type="password"
        />
      </Stack>
      {error && !currentPasswordError && !newPasswordError && <Typography color="error" role="alert" sx={{ mt: 2 }} variant="body2">{error.message}</Typography>}
      {message && <Typography color="success" role="status" sx={{ mt: 2 }} variant="body2">{message}</Typography>}
      <Stack direction="row" sx={{ mt: 2.5 }}>
        <Button loading={isSubmitting} type="submit" variant="contained">{hasPassword ? t('password.change') : t('password.set')}</Button>
      </Stack>
    </Panel>
  )
}
