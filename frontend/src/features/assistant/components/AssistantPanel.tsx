import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import IconButton from '@mui/material/IconButton'
import Paper from '@mui/material/Paper'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Tooltip from '@mui/material/Tooltip'
import Typography from '@mui/material/Typography'
import { useEffect, useRef, useState, type FormEvent, type KeyboardEvent, type PointerEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, useLocation } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { CloseIcon, SendIcon, SparkleIcon } from '../../../shared/components/ActionIcons'
import { RichHtml } from '../../../shared/components/RichHtml'
import { createAuthUrl } from '../../auth/utils/returnUrl'
import type { TopicAssistant } from '../hooks/useTopicAssistant'

const MAX_QUESTION_LENGTH = 1_000
const MIN_WIDTH = 320
// Khoảng cách từ khung tới mép phải màn hình.
const RIGHT_GAP = 24
const KEY_STEP = 40

interface ResizeHandleProps {
  label: string
  width: number
  onChange: (width: number) => void
}

// Mép trái của khung: kéo bằng chuột, hoặc chọn rồi bấm mũi tên trái, phải.
const ResizeHandle = ({ label, width, onChange }: ResizeHandleProps) => {
  const change = (next: number) => {
    const max = document.documentElement.clientWidth - RIGHT_GAP * 2
    onChange(Math.max(MIN_WIDTH, Math.min(max, next)))
  }

  const handlePointerMove = (event: PointerEvent<HTMLElement>) => {
    if (!event.currentTarget.hasPointerCapture(event.pointerId)) return
    change(document.documentElement.clientWidth - RIGHT_GAP - event.clientX)
  }

  const handleKeyDown = (event: KeyboardEvent) => {
    if (event.key === 'ArrowLeft') change(width + KEY_STEP)
    if (event.key === 'ArrowRight') change(width - KEY_STEP)
  }

  return (
    <Box
      aria-label={label}
      aria-orientation="vertical"
      aria-valuemin={MIN_WIDTH}
      aria-valuenow={Math.round(width)}
      onKeyDown={handleKeyDown}
      // Giữ con trỏ để kéo nhanh ra ngoài mép khung vẫn không bị tuột.
      onPointerDown={(event) => event.currentTarget.setPointerCapture(event.pointerId)}
      onPointerMove={handlePointerMove}
      role="separator"
      sx={{
        position: 'absolute',
        zIndex: 1,
        top: 0,
        bottom: 0,
        left: -4,
        width: 10,
        display: { xs: 'none', sm: 'block' },
        cursor: 'ew-resize',
        touchAction: 'none',
        '&::after': { content: '""', position: 'absolute', top: 'calc(50% - 20px)', left: 6, width: 4, height: 40, borderRadius: 2, bgcolor: 'divider' },
        '&:hover::after, &:focus-visible::after': { bgcolor: 'primary.main' },
      }}
      tabIndex={0}
    />
  )
}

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

// Nút tròn mở khung trò chuyện. Vị trí nằm trong topicActionRail.css, cùng chỗ với nút lên đầu trang.
export const AssistantButton = ({ onClick }: { onClick: () => void }) => {
  const { t } = useTranslation('topics')

  return (
    <Tooltip arrow placement="left" title={t('assistant.open')}>
      <IconButton
        aria-label={t('assistant.open')}
        className="assistant-button"
        onClick={onClick}
        sx={{
          width: 44,
          height: 44,
          border: 1,
          borderColor: 'var(--color-primary-border)',
          borderRadius: '8px',
          bgcolor: 'background.paper',
          color: 'primary.main',
          boxShadow: '0 4px 14px rgba(16, 24, 40, 0.25)',
          '&:hover': { bgcolor: 'var(--color-primary-soft)' },
        }}
      >
        <SparkleIcon size={22} />
      </IconButton>
    </Tooltip>
  )
}

// Khung trò chuyện với trợ lý AI: nổi ở góc dưới bên phải để vừa đọc vừa hỏi, phủ kín màn hình trên điện thoại.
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
        right: { xs: 0, sm: RIGHT_GAP },
        bottom: { xs: 0, sm: 24 },
        width: { xs: '100%', sm: assistant.width },
        maxWidth: { sm: `calc(100% - ${RIGHT_GAP * 2}px)` },
        height: { xs: '100%', sm: 'min(560px, calc(100% - 48px - var(--header-space)))' },
        display: 'flex',
        flexDirection: 'column',
        border: 1,
        borderColor: 'divider',
        borderRadius: { xs: 0, sm: 2 },
        backgroundImage: 'none',
      }}
    >
      <ResizeHandle label={t('assistant.resize')} onChange={assistant.setWidth} width={assistant.width} />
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
