import Button from '@mui/material/Button'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useState } from 'react'
import { DialogFrame } from '../../../shared/feedback/DialogFrame'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import type { PendingMedia } from '../types/adminMedia'

// Gỡ một video khỏi bài: lý do được gửi cho người đăng và ghi vào nhật ký quản trị.
export const MediaRejectDialog = ({ media, onClose, onConfirm }: {
  media: PendingMedia
  onClose: () => void
  onConfirm: (reason: string) => Promise<void>
}) => {
  const [reason, setReason] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [isBusy, setIsBusy] = useState(false)
  const trimmed = reason.trim()
  const canSubmit = trimmed.length >= 5 && trimmed.length <= 300
  const kind = media.contentType.startsWith('video/') ? 'video' : 'ảnh'

  const submit = async () => {
    if (!canSubmit || isBusy) return
    setIsBusy(true)
    setError(null)
    try {
      await onConfirm(trimmed)
    } catch (requestError) {
      setError(getActionError(requestError, 'Không thể gỡ video lúc này.'))
      setIsBusy(false)
    }
  }

  return (
    <DialogFrame
      actions={
        <>
          <Button disabled={isBusy} onClick={onClose} variant="outlined">Hủy</Button>
          <Button color="error" disabled={!canSubmit} loading={isBusy} onClick={() => void submit()} variant="contained">Gỡ {kind}</Button>
        </>
      }
      error={error}
      onClose={() => { if (!isBusy) onClose() }}
      title={`Gỡ ${kind} khỏi bài?`}
    >
      <Typography sx={{ lineHeight: '1.6rem' }} variant="body2">
        {kind === 'video' ? 'Video' : 'Ảnh'} sẽ bị xóa khỏi bài "{media.topic.title}" và khỏi kho lưu trữ.
        {media.topic.isAwaitingReview ? ' Bài chưa lên nên sẽ về bản nháp để tác giả sửa rồi đăng lại.' : ' Phần còn lại của bài giữ nguyên.'}
        {' '}{media.uploader.displayName} sẽ nhận thông báo kèm lý do bên dưới.
      </Typography>
      <TextField
        autoFocus
        disabled={isBusy}
        fullWidth
        helperText={`${trimmed.length}/300 ký tự, tối thiểu 5.`}
        label="Lý do gỡ"
        minRows={2}
        multiline
        onChange={(event) => setReason(event.target.value)}
        placeholder="Ví dụ: Video có hình ảnh bạo lực, không phù hợp với cộng đồng."
        slotProps={{ htmlInput: { maxLength: 300 } }}
        sx={{ mt: 2.5 }}
        value={reason}
      />
    </DialogFrame>
  )
}
