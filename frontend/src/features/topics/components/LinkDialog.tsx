import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import { useState, type FormEvent } from 'react'
import { DialogFrame } from '../../../shared/feedback/DialogFrame'
import type { useRichTextEditor } from '../hooks/useRichTextEditor'

type LinkState = ReturnType<typeof useRichTextEditor>['link']

// Hộp thoại chèn hoặc sửa link, thay cho hộp hỏi mặc định của trình duyệt.
export const LinkDialog = ({ link }: { link: LinkState }) => {
  if (!link.draft) return null
  // key: mỗi lần mở là một form mới, lấy đúng link đang sửa.
  return <LinkForm key={`${link.draft.href}|${link.draft.needsText}`} link={link} />
}

const LinkForm = ({ link }: { link: LinkState }) => {
  const draft = link.draft!
  const [href, setHref] = useState(draft.href)
  const [text, setText] = useState('')
  const [error, setError] = useState<string | null>(null)

  const submit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    // Form nằm trong form của trang viết bài: không để sự kiện gửi lan ra form ngoài.
    event.stopPropagation()
    setError(link.apply(href, text))
  }

  return (
    <DialogFrame
      actions={
        <>
          {draft.isEditing && <Button color="error" onClick={link.remove} sx={{ mr: 'auto' }}>Bỏ link</Button>}
          <Button onClick={link.cancel} variant="outlined">Hủy</Button>
          <Button form="editor-link-form" type="submit" variant="contained">{draft.isEditing ? 'Lưu' : 'Chèn link'}</Button>
        </>
      }
      error={error}
      onClose={link.cancel}
      title={draft.isEditing ? 'Sửa link' : 'Chèn link'}
      width={460}
    >
      <form id="editor-link-form" noValidate onSubmit={submit}>
        <Stack spacing={2}>
          <TextField
            autoFocus
            label="Địa chỉ"
            onChange={(event) => setHref(event.target.value)}
            placeholder="https://github.com/..."
            slotProps={{ htmlInput: { inputMode: 'url', spellCheck: false } }}
            value={href}
          />
          {draft.needsText && (
            <TextField
              helperText="Để trống thì hiện chính địa chỉ."
              label="Chữ hiển thị"
              onChange={(event) => setText(event.target.value)}
              value={text}
            />
          )}
        </Stack>
      </form>
    </DialogFrame>
  )
}
