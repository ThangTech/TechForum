import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useState, type FormEvent } from 'react'
import type { AdminAccount, PunishmentKind } from '../types/adminAccounts'
import { DialogFrame } from '../../../shared/feedback/DialogFrame'
import { useDiscardGuard } from '../../../shared/feedback/useDiscardGuard'
import { isPunished } from '../utils/punishment'
import { PunishmentHistory } from './PunishmentHistory'

// Các mức thời hạn hay dùng; vẫn chọn được ngày giờ cụ thể ở ô bên dưới.
const durationPresets = [
  { label: '1 ngày', days: 1 },
  { label: '7 ngày', days: 7 },
  { label: '30 ngày', days: 30 },
  { label: 'Vô thời hạn', days: 0 },
]

const dialogTexts = {
  lock: {
    start: 'Khóa tài khoản',
    end: 'Mở khóa tài khoản',
    startDescription: (name: string) => `Khóa quyền truy cập của ${name}. Phiên đăng nhập hiện tại sẽ mất hiệu lực ở yêu cầu tiếp theo.`,
    endDescription: (name: string) => `Khôi phục quyền truy cập của ${name}.`,
  },
  mute: {
    start: 'Cấm đăng bài',
    end: 'Gỡ cấm đăng bài',
    startDescription: (name: string) => `${name} vẫn đăng nhập, đọc và bình chọn được, nhưng không đăng bài, trả lời hay tải tệp. Người này nhận thông báo kèm lý do.`,
    endDescription: (name: string) => `Cho ${name} đăng bài và trả lời trở lại.`,
  },
}

// Giá trị cho ô datetime-local theo giờ trên máy (không có múi giờ).
const toLocalInput = (days: number) => {
  const date = new Date(Date.now() + days * 24 * 60 * 60 * 1000)
  const pad = (value: number) => String(value).padStart(2, '0')
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}

interface AccountPunishmentDialogProps {
  account: AdminAccount
  kind: PunishmentKind
  isBusy: boolean
  requestError: string | null
  onClose: () => void
  onConfirm: (reason: string | null, expiresAtUtc: string | null) => void
}

// Khóa tài khoản hoặc cấm đăng bài: cùng cần lý do và thời hạn. Đang bị phạt thì hộp thoại chỉ hỏi có gỡ không.
export const AccountPunishmentDialog = ({ account, kind, isBusy, requestError, onClose, onConfirm }: AccountPunishmentDialogProps) => {
  const [reason, setReason] = useState('')
  const [until, setUntil] = useState('')
  const [validationError, setValidationError] = useState<string | null>(null)
  const texts = dialogTexts[kind]
  const isEnding = isPunished(account, kind)
  const title = isEnding ? texts.end : texts.start

  const close = () => {
    if (!isBusy) onClose()
  }
  const { requestClose, discardDialog } = useDiscardGuard(reason.trim() !== '' || until !== '', close)
  const closeIfIdle = () => {
    if (!isBusy) requestClose()
  }

  const submit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    if (isBusy) return
    if (isEnding) {
      onConfirm(null, null)
      return
    }
    if (!reason.trim()) {
      setValidationError('Vui lòng ghi lý do.')
      return
    }
    if (until && !(new Date(until).getTime() > Date.now())) {
      setValidationError('Thời hạn phải ở tương lai.')
      return
    }
    setValidationError(null)
    onConfirm(reason.trim(), until ? new Date(until).toISOString() : null)
  }

  return (
    <>
      <DialogFrame
        actions={
          <>
            <Button disabled={isBusy} onClick={closeIfIdle} variant="outlined">Hủy</Button>
            {/* The button is outside the form, so the "form" attribute connects it to the form. */}
            <Button disabled={isBusy} form="account-punishment-form" loading={isBusy} type="submit" variant="contained">{title}</Button>
          </>
        }
        error={validationError || requestError}
        onClose={closeIfIdle}
        title={title}
        width={500}
      >
        <form id="account-punishment-form" onSubmit={submit}>
          <Typography color="text.secondary" sx={{ lineHeight: '1.5rem' }} variant="body2">
            {isEnding ? texts.endDescription(account.displayName) : texts.startDescription(account.displayName)}
          </Typography>
          {!isEnding && (
            <>
              <Stack spacing={2} sx={{ mt: 2.5 }}>
                <TextField
                  disabled={isBusy}
                  id="account-punishment-reason"
                  label="Lý do"
                  minRows={3}
                  multiline
                  onChange={(event) => setReason(event.target.value)}
                  placeholder="Ví dụ: Đăng nội dung spam nhiều lần dù đã được nhắc nhở."
                  required
                  slotProps={{ htmlInput: { maxLength: 1000 } }}
                  value={reason}
                />
                <Stack aria-label="Chọn nhanh thời hạn" direction="row" role="group" sx={{ flexWrap: 'wrap', gap: 1 }}>
                  {durationPresets.map((preset) => (
                    <Button disabled={isBusy} key={preset.label} onClick={() => setUntil(preset.days ? toLocalInput(preset.days) : '')} size="small" variant="outlined">
                      {preset.label}
                    </Button>
                  ))}
                </Stack>
                <TextField
                  disabled={isBusy}
                  id="account-punishment-until"
                  label="Đến thời điểm"
                  onChange={(event) => setUntil(event.target.value)}
                  slotProps={{ inputLabel: { shrink: true } }}
                  type="datetime-local"
                  value={until}
                />
              </Stack>
              <Typography color="text.secondary" sx={{ mt: 1, fontSize: '0.75rem' }}>
                Để trống nếu vô thời hạn. Thời điểm theo giờ trên thiết bị của bạn.
              </Typography>
            </>
          )}
        </form>
        <PunishmentHistory userId={account.id} />
      </DialogFrame>
      {discardDialog}
    </>
  )
}
