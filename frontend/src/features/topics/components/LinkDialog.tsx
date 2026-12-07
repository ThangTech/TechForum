import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import { useState, type FormEvent } from 'react'
import { DialogFrame } from '../../../shared/feedback/DialogFrame'
import type { useRichTextEditor } from '../hooks/useRichTextEditor'
import { useTranslation } from 'react-i18next'

type LinkState = ReturnType<typeof useRichTextEditor>['link']

// Hộp thoại chèn hoặc sửa link, thay cho hộp hỏi mặc định của trình duyệt.
export const LinkDialog = ({ link }: { link: LinkState }) => {
  if (!link.draft) return null
  // key: mỗi lần mở là một form mới, lấy đúng link đang sửa.
  return <LinkForm key={`${link.draft.href}|${link.draft.needsText}`} link={link} />
}

const LinkForm = ({ link }: { link: LinkState }) => {
  const { t } = useTranslation(['topics', 'common'])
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
          {draft.isEditing && <Button color="error" onClick={link.remove} sx={{ mr: 'auto' }}>{t('editor.link.remove')}</Button>}
          <Button onClick={link.cancel} variant="outlined">{t('common:confirm.cancel')}</Button>
          <Button form="editor-link-form" type="submit" variant="contained">{draft.isEditing ? t('editor.link.save') : t('editor.link.insert')}</Button>
        </>
      }
      error={error}
      onClose={link.cancel}
      title={draft.isEditing ? t('editor.link.edit') : t('editor.link.insert')}
      width={460}
    >
      <form id="editor-link-form" noValidate onSubmit={submit}>
        <Stack spacing={2}>
          <TextField
            autoFocus
            label={t('editor.link.address')}
            onChange={(event) => setHref(event.target.value)}
            placeholder="https://github.com/..."
            slotProps={{ htmlInput: { inputMode: 'url', spellCheck: false } }}
            value={href}
          />
          {draft.needsText && (
            <TextField
              helperText={t('editor.link.textHelp')}
              label={t('editor.link.text')}
              onChange={(event) => setText(event.target.value)}
              value={text}
            />
          )}
        </Stack>
      </form>
    </DialogFrame>
  )
}
