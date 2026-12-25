import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import IconButton from '@mui/material/IconButton'
import Paper from '@mui/material/Paper'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useEffect, useRef, useState, type FormEvent, type KeyboardEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useLocation } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { CloseIcon, SendIcon, SparkleIcon } from '../../../shared/components/ActionIcons'
import { RichHtml } from '../../../shared/components/RichHtml'
import { createAuthUrl } from '../../auth/utils/returnUrl'
import type { TopicAssistant } from '../hooks/useTopicAssistant'

const MAX_QUESTION_LENGTH = 1_000

const Question = ({ text }: { text: string }) => (
  <Box data-question sx={{ alignSelf: 'flex-end', flexShrink: 0, maxWidth: '88%', px: 1.5, py: 1, borderRadius: 2, bgcolor: 'var(--color-primary-soft)' }}>
    <Typography
      sx={{
        fontSize: '0.875rem',
        whiteSpace: 'pre-wrap',
        overflowWrap: 'anywhere',
        // Câu hỏi có thể kèm cả khối code: chỉ hiện vài dòng đầu.
        display: '-webkit-box',
        WebkitBoxOrient: 'vertical',
        WebkitLineClamp: 5,
        overflow: 'hidden',
      }}
    >
      {text}
    </Typography>
  </Box>
)

// Khung trò chuyện với trợ lý AI: nổi bên phải trên máy tính để vừa đọc vừa hỏi, phủ kín màn hình trên điện thoại.
export const AssistantPanel = ({ assistant }: { assistant: TopicAssistant }) => {
  const { t } = useTranslation('topics')
  const location = useLocation()
  const [draft, setDraft] = useState('')
  const listRef = useRef<HTMLDivElement>(null)
  const { turns, lastRequest, isPending, error } = assistant

  // Có câu hỏi hoặc câu trả lời mới thì đưa câu hỏi cuối lên đầu khung, để đọc câu trả lời từ dòng đầu tiên.
  useEffect(() => {
    const list = listRef.current
    const last = [...(list?.querySelectorAll<HTMLElement>('[data-question]') ?? [])].at(-1)
    if (list && last) list.scrollTop = last.offsetTop - 12
  }, [turns.length, isPending])

  const submit = (event?: FormEvent) => {
    event?.preventDefault()
    if (isPending || !draft.trim()) return
    assistant.ask(draft)
    setDraft('')
  }

  const handleInputKeyDown = (event: KeyboardEvent) => {
    // isComposing: bộ gõ tiếng Việt đang ghép chữ thì Enter là để chốt chữ, chưa phải gửi.
    if (event.key !== 'Enter' || event.shiftKey || event.nativeEvent.isComposing) return
    event.preventDefault()
    submit()
  }

  return (
    <Paper
      aria-label={t('assistant.title')}
      component="section"
      elevation={8}
      onKeyDown={(event) => event.key === 'Escape' && assistant.close()}
      role="dialog"
      sx={{
        position: 'fixed',
        zIndex: 1100,
        top: { xs: 0, sm: 'calc(24px + var(--header-space))' },
        right: { xs: 0, sm: 24 },
        bottom: { xs: 0, sm: 24 },
        width: { xs: '100%', sm: 400 },
        display: 'flex',
        flexDirection: 'column',
        border: 1,
        borderColor: 'divider',
        borderRadius: { xs: 0, sm: 2 },
        backgroundImage: 'none',
      }}
    >
      <Stack direction="row" sx={{ alignItems: 'center', gap: 1, px: 2, py: 1, borderBottom: 1, borderColor: 'divider' }}>
        <Box sx={{ display: 'flex', color: 'primary.main' }}><SparkleIcon size={20} /></Box>
        <Typography component="h2" sx={{ flex: 1, fontSize: '1rem', fontWeight: 700 }}>{t('assistant.title')}</Typography>
        <IconButton aria-label={t('assistant.close')} onClick={assistant.close}><CloseIcon size={20} /></IconButton>
      </Stack>

      <Stack aria-live="polite" ref={listRef} sx={{ position: 'relative', flex: 1, gap: 1.5, p: 2, overflowY: 'auto' }}>
        {turns.length === 0 && !lastRequest && (
          <Typography color="text.secondary" sx={{ fontSize: '0.875rem' }}>{t('assistant.intro')}</Typography>
        )}
        {turns.map((turn, index) => (
          <Stack key={index} sx={{ gap: 1.5 }}>
            <Question text={turn.question} />
            <RichHtml
              className="reading-content"
              html={turn.reply.html}
              sx={{ fontSize: '0.875rem', lineHeight: 1.7, '& > :first-of-type': { mt: 0 }, '& p, & ul, & ol': { my: 1 }, '& ul, & ol': { pl: 2.5 } }}
            />
          </Stack>
        ))}
        {lastRequest && <Question text={lastRequest.question} />}
        {isPending && <Typography color="text.secondary" role="status" sx={{ fontSize: '0.875rem' }}>{t('assistant.thinking')}</Typography>}
        {error && (
          <Alert action={<Button color="inherit" onClick={assistant.retry} size="small">{t('assistant.retry')}</Button>} severity="warning">
            {error}
          </Alert>
        )}
      </Stack>

      <Stack sx={{ gap: 1, p: 2, borderTop: 1, borderColor: 'divider' }}>
        {assistant.isSignedIn ? (
          <>
            <Stack direction="row" sx={{ flexWrap: 'wrap', gap: 1 }}>
              <Button disabled={isPending} onClick={assistant.summarize} size="small" variant="outlined">{t('assistant.summarize')}</Button>
              <Button disabled={isPending} onClick={() => assistant.ask(t('assistant.simplify'))} size="small" variant="outlined">{t('assistant.simplify')}</Button>
            </Stack>
            <Stack component="form" direction="row" onSubmit={submit} sx={{ alignItems: 'flex-end', gap: 1 }}>
              <TextField
                autoFocus
                fullWidth
                maxRows={5}
                multiline
                onChange={(event) => setDraft(event.target.value)}
                onKeyDown={handleInputKeyDown}
                placeholder={t('assistant.placeholder')}
                size="small"
                slotProps={{ htmlInput: { 'aria-label': t('assistant.placeholder'), maxLength: MAX_QUESTION_LENGTH } }}
                value={draft}
              />
              <IconButton aria-label={t('assistant.send')} color="primary" disabled={isPending || !draft.trim()} type="submit">
                <SendIcon size={20} />
              </IconButton>
            </Stack>
          </>
        ) : (
          <Button component={Link} to={createAuthUrl(appRoutes.login, `${location.pathname}${location.search}`)} variant="contained">
            {t('assistant.signIn')}
          </Button>
        )}
        <Typography color="text.secondary" sx={{ fontSize: '0.75rem' }}>{t('assistant.disclaimer')}</Typography>
      </Stack>
    </Paper>
  )
}
