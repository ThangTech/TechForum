import Button from '@mui/material/Button'
import Dialog from '@mui/material/Dialog'
import DialogActions from '@mui/material/DialogActions'
import DialogContent from '@mui/material/DialogContent'
import DialogTitle from '@mui/material/DialogTitle'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { useAnswerWrites } from '../hooks/answers'
import { useMentionPicker } from '../hooks/useMentionPicker'
import type { Answer } from '../types/answers'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import { useDiscardGuard } from '../../../shared/feedback/useDiscardGuard'
import { ProfanityNotice } from '../../moderation/components/ProfanityNotice'
import { useContentCheck } from '../../moderation/hooks/moderation'
import { useRichTextEditor } from '../../topics/hooks/useRichTextEditor'
import { AnswerEditor } from './AnswerEditor'
import { useTranslation } from 'react-i18next'
import { defaultFieldLabels } from '../../moderation/utils/moderationNotice'

export const AnswerEditDialog = ({ answer, onClose, onUpdated }: {
  answer: Answer
  onClose: () => void
  onUpdated: (answer: Answer) => void
}) => {
  const { t } = useTranslation(['answers', 'common'])
  const writes = useAnswerWrites()
  const [content, setContent] = useState<string | null>(null)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)
  // null: chưa sửa gì (TipTap có thể đổi cách viết HTML cũ khi mở, không tính là đã sửa).
  const isDirty = content !== null
  const contentCheck = useContentCheck({ bodyHtml: content ?? answer.bodyHtml })
  const mentionPicker = useMentionPicker(answer.topicId)
  const editor = useRichTextEditor({
    value: answer.bodyHtml,
    onChange: setContent,
    mediaUsage: 'answer',
    characterLimit: 20_000,
    label: t('form.editLabel'),
    extraExtensions: [mentionPicker.extension],
  })
  const { requestClose, discardDialog } = useDiscardGuard(isDirty, onClose)
  const closeIfIdle = () => {
    if (!isSaving) requestClose()
  }
  const save = async () => {
    if (editor.isUploading) { setError(t('form.uploadingSave')); return }
    if (!isDirty) { onClose(); return }
    if (!content?.trim() || editor.editor.isEmpty) { setError(t('form.emptyEdit')); return }
    setIsSaving(true); setError(null)
    try { onUpdated(await writes.update(answer.topicId, answer.id, content)) }
    catch (requestError) { setError(getActionError(requestError, t('form.editError'))) }
    finally { setIsSaving(false) }
  }
  return (
    <>
    <Dialog open onClose={(_, reason) => { if (reason !== 'backdropClick') closeIfIdle() }} maxWidth={false} slotProps={{ paper: { 'aria-label': t('form.editTitle'), sx: { width: 680, maxWidth: 'calc(100% - 32px)' } } }}>
      <DialogTitle sx={{ px: 3, pt: 3, pb: 0, color: 'var(--color-heading)', fontSize: '1.25rem', fontWeight: 800 }}>{t('form.editTitle')}</DialogTitle>
      <DialogContent sx={{ px: 3, pt: 2.5, pb: 0 }}>
        <AnswerEditor editor={editor} mentionPicker={mentionPicker} />
        <ProfanityNotice labels={{ ...defaultFieldLabels(), bodyHtml: t('form.bodyName') }} result={contentCheck.result} />
        {error && <Typography color="error" role="alert" sx={{ mt: 1.5 }} variant="body2">{error}</Typography>}
      </DialogContent>
      <DialogActions sx={{ p: 3, gap: 1.5 }}>
        <Button disabled={isSaving} onClick={closeIfIdle} variant="outlined">{t('common:confirm.cancel')}</Button>
        <Button disabled={isSaving || editor.isUploading} loading={isSaving} onClick={() => void save()} variant="contained">{isSaving ? t('form.saving') : t('form.saveChanges')}</Button>
      </DialogActions>
    </Dialog>
    {discardDialog}
    </>
  )
}
