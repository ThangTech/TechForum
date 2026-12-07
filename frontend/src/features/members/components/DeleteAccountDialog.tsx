import Button from '@mui/material/Button'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { DialogFrame } from '../../../shared/feedback/DialogFrame'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import { useTranslation } from 'react-i18next'

// Xoá tài khoản: nói rõ cái gì mất, cái gì còn, rồi bắt gõ "XÓA" (và mật khẩu) để không bấm nhầm.
export const DeleteAccountDialog = ({ hasPassword, onClose, onConfirm }: {
  hasPassword: boolean
  onClose: () => void
  onConfirm: (password: string | null, confirmation: string) => Promise<void>
}) => {
  const { t } = useTranslation(['members', 'common'])
  // Chữ phải gõ để xác nhận: "XÓA" hoặc "DELETE" theo ngôn ngữ; API nhận cả hai.
  const confirmWord = t('deleteAccount.confirmWord')
  const [password, setPassword] = useState('')
  const [confirmation, setConfirmation] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [isBusy, setIsBusy] = useState(false)
  const canSubmit = confirmation.trim() === confirmWord && (!hasPassword || password !== '')

  const submit = async () => {
    if (!canSubmit || isBusy) return
    setIsBusy(true)
    setError(null)
    try {
      await onConfirm(hasPassword ? password : null, confirmation.trim())
    } catch (requestError) {
      setError(getActionError(requestError, t('deleteAccount.error')))
      setIsBusy(false)
    }
  }

  return (
    <DialogFrame
      actions={
        <>
          <Button disabled={isBusy} onClick={onClose} variant="outlined">{t('common:confirm.cancel')}</Button>
          <Button color="error" disabled={!canSubmit} loading={isBusy} onClick={() => void submit()} variant="contained">{t('deleteAccount.submit')}</Button>
        </>
      }
      error={error}
      onClose={() => { if (!isBusy) onClose() }}
      open
      title={t('deleteAccount.title')}
    >
      <Typography sx={{ lineHeight: '1.6rem' }} variant="body2">
        {t('deleteAccount.removed')}
      </Typography>
      <Typography color="text.secondary" sx={{ mt: 1, lineHeight: '1.6rem' }} variant="body2">
        {t('deleteAccount.kept')}
      </Typography>
      {hasPassword && (
        <TextField
          autoComplete="current-password"
          disabled={isBusy}
          fullWidth
          label={t('deleteAccount.currentPassword')}
          onChange={(event) => setPassword(event.target.value)}
          sx={{ mt: 2.5 }}
          type="password"
          value={password}
        />
      )}
      <TextField
        disabled={isBusy}
        fullWidth
        helperText={t('deleteAccount.confirmHelp', { word: confirmWord })}
        label={t('deleteAccount.confirmLabel')}
        onChange={(event) => setConfirmation(event.target.value)}
        sx={{ mt: 2 }}
        value={confirmation}
      />
    </DialogFrame>
  )
}
