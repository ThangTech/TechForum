import Button from '@mui/material/Button'
import MenuItem from '@mui/material/MenuItem'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { useReportWrites } from '../hooks/reports'
import type { ReportReason, ReportTargetType } from '../types/reports'
import { ApiError } from '../../../shared/api/client'
import { DialogFrame } from '../../../shared/feedback/DialogFrame'
import { useDiscardGuard } from '../../../shared/feedback/useDiscardGuard'
import { useTranslation } from 'react-i18next'
import { formatNumber } from '../../../shared/i18n/format'

interface ReportDialogProps {
  isOpen: boolean
  onClose: () => void
  targetId: string
  targetType: ReportTargetType
}

// Tên lý do nằm trong từ điển reports (reasons.*).
const reasonOptions: ReportReason[] = ['spam', 'harassment', 'misinformation', 'copyright', 'other']

export const ReportDialog = ({ isOpen, onClose, targetId, targetType }: ReportDialogProps) => {
  const { t } = useTranslation(['reports', 'common'])
  const writes = useReportWrites()
  const [reason, setReason] = useState<ReportReason>('spam')
  const [details, setDetails] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [isSubmitted, setIsSubmitted] = useState(false)

  const close = () => {
    if (isSubmitting) return
    setReason('spam')
    setDetails('')
    setError(null)
    setIsSubmitted(false)
    onClose()
  }

  const { requestClose, discardDialog } = useDiscardGuard(reason !== 'spam' || details.trim() !== '', close)
  const closeIfIdle = () => {
    if (!isSubmitting) requestClose()
  }

  const submit = async () => {
    const normalizedDetails = details.trim()
    if (reason === 'other' && !normalizedDetails) {
      setError(t('dialog.otherRequired'))
      return
    }

    setIsSubmitting(true)
    setError(null)
    try {
      await writes.create({
        targetType,
        targetId,
        reason,
        details: normalizedDetails || null,
      })
      setIsSubmitted(true)
    } catch (requestError) {
      setError(
        requestError instanceof ApiError
          ? requestError.message
          : t('dialog.error'),
      )
    } finally {
      setIsSubmitting(false)
    }
  }

  if (isSubmitted) {
    return (
      <DialogFrame
        actions={<Button onClick={close} variant="contained">{t('dialog.close')}</Button>}
        closeOnBackdropClick
        onClose={close}
        open={isOpen}
        title={t('dialog.sentTitle')}
      >
        <Typography color="text.secondary" sx={{ lineHeight: '1.5rem' }} variant="body2">
          {t('dialog.sent')}
        </Typography>
      </DialogFrame>
    )
  }

  return (
    <>
    <DialogFrame
      actions={
        <>
          <Button disabled={isSubmitting} onClick={closeIfIdle} variant="outlined">{t('common:confirm.cancel')}</Button>
          <Button disabled={isSubmitting} loading={isSubmitting} onClick={() => void submit()} variant="contained">{isSubmitting ? t('dialog.sending') : t('dialog.send')}</Button>
        </>
      }
      error={error}
      onClose={closeIfIdle}
      open={isOpen}
      title={t('dialog.title')}
    >
      <Typography color="text.secondary" sx={{ lineHeight: '1.5rem' }} variant="body2">
        {t('dialog.lead')}
      </Typography>
      <Stack spacing={2} sx={{ mt: 2.5 }}>
        <TextField
          disabled={isSubmitting}
          id={`report-reason-${targetType}-${targetId}`}
          label={t('dialog.reason')}
          onChange={(event) => setReason(event.target.value as ReportReason)}
          select
          value={reason}
        >
          {reasonOptions.map((option) => (
            <MenuItem key={option} value={option}>{t(`reasons.${option}`)}</MenuItem>
          ))}
        </TextField>
        <TextField
          disabled={isSubmitting}
          helperText={`${details.length}/${formatNumber(1000)}`}
          id={`report-details-${targetType}-${targetId}`}
          label={reason === 'other' ? t('dialog.detailsRequired') : t('dialog.detailsOptional')}
          minRows={4}
          multiline
          onChange={(event) => setDetails(event.target.value)}
          placeholder={t('dialog.detailsPlaceholder')}
          slotProps={{ formHelperText: { sx: { textAlign: 'right' } }, htmlInput: { maxLength: 1000 }, inputLabel: { shrink: true } }}
          value={details}
        />
      </Stack>
    </DialogFrame>
    {discardDialog}
    </>
  )
}
