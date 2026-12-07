import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { useForm, useWatch } from 'react-hook-form'
import { ApiError } from '../../../shared/api/client'
import { getFieldError } from '../../../shared/api/fieldErrors'
import { FormTextField } from '../../../shared/components/FormTextField'
import { Panel } from '../../../shared/components/Panel'
import { useToast } from '../../../shared/feedback/toastState'
import { useTranslation } from 'react-i18next'

interface ProfileFormValues {
  displayName: string
  bio: string
}

interface ProfileFormProps {
  displayName: string
  bio: string | null
  onSave: (displayName: string, bio: string | null) => Promise<void>
}

export const ProfileForm = ({ displayName, bio, onSave }: ProfileFormProps) => {
  const { t } = useTranslation('members')
  const [error, setError] = useState<ApiError | null>(null)
  const { showToast } = useToast()
  const { control, handleSubmit, reset, formState: { isSubmitting } } = useForm<ProfileFormValues>({
    defaultValues: { displayName, bio: bio ?? '' },
  })
  const bioValue = useWatch({ control, name: 'bio' })

  const submitProfile = async (values: ProfileFormValues) => {
    setError(null)
    try {
      const trimmedBio = values.bio.trim()
      await onSave(values.displayName, trimmedBio || null)
      reset({ displayName: values.displayName.trim(), bio: trimmedBio })
      showToast(t('profileForm.saved'))
    } catch (requestError) {
      setError(requestError instanceof ApiError
        ? requestError
        : new ApiError(0, t('profileForm.error')))
    }
  }

  const displayNameError = getFieldError(error, 'displayName')

  return (
    <Panel component="form" noValidate onSubmit={handleSubmit(submitProfile)} sx={{ p: 3, overflow: 'visible' }}>
      <Typography component="h2" sx={{ color: 'var(--color-heading)', fontSize: '1.25rem', fontWeight: 800 }}>{t('profileForm.title')}</Typography>
      <Typography color="text.secondary" sx={{ mt: 1, lineHeight: '1.5rem' }} variant="body2">{t('profileForm.lead')}</Typography>
      <Box sx={{ mt: 2.5 }}>
        <FormTextField
          autoComplete="name"
          control={control}
          label={t('profileForm.displayName')}
          name="displayName"
          required
          rules={{ required: t('profileForm.displayNameRequired') }}
          serverError={displayNameError}
        />
      </Box>
      <Box sx={{ mt: 2 }}>
        <FormTextField
          control={control}
          id="profile-bio"
          label={t('profileForm.bio')}
          minRows={4}
          multiline
          name="bio"
          placeholder={t('profileForm.bioPlaceholder')}
          slotProps={{ htmlInput: { maxLength: 500 } }}
        />
        <Typography color="text.secondary" sx={{ mt: 0.5, textAlign: 'right', fontSize: '0.75rem' }}>{bioValue.length}/500</Typography>
      </Box>
      {error && !displayNameError && <Typography color="error" role="alert" sx={{ mt: 2 }} variant="body2">{error.message}</Typography>}
      <Stack direction="row" sx={{ mt: 2.5 }}>
        <Button loading={isSubmitting} type="submit" variant="contained">{t('profileForm.submit')}</Button>
      </Stack>
    </Panel>
  )
}
