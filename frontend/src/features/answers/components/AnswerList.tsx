import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Chip from '@mui/material/Chip'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { keyframes } from '@mui/material/styles'
import { AnimatePresence } from 'motion/react'
import * as m from 'motion/react-m'
import { Link } from 'react-router-dom'
import { useState } from 'react'
import { RichHtml } from '../../../shared/components/RichHtml'
import { useAnswerWrites } from '../hooks/answers'
import type { Answer, AnswerPage } from '../types/answers'
import { setAnswerVote } from '../../interactions/api/votes'
import type { VoteState } from '../../interactions/types/votes'
import { ApiError } from '../../../shared/api/client'
import { useAuth } from '../../auth/hooks/authState'
import { appRoutes } from '../../../app/appRoutes'
import { CheckCircleIcon, PencilIcon, ReplyIcon, TrashIcon } from '../../../shared/components/ActionIcons'
import { IconActionButton } from '../../../shared/components/IconActionButton'
import { VoteControl } from '../../interactions/components/VoteControl'
import { getNextVote, type VoteDirection } from '../../interactions/utils/voteLogic'
import { ReportAction } from '../../reports/components/ReportAction'
import { ConfirmDialog } from '../../../shared/feedback/ConfirmDialog'
import { AnswerEditDialog, AnswerForm } from './LazyAnswerForms'
import { useTranslation } from 'react-i18next'
import { formatDate } from '../../../shared/i18n/format'

interface AnswerListProps {
  acceptingAnswerId: string | null
  canAcceptAnswers: boolean
  data: AnswerPage
  // Đổi khi sang trang khác hoặc sắp xếp khác.
  listKey: string
  isLocked: boolean
  // Câu trả lời thành viên vừa gửi: trượt vào và sáng nền vài giây để dễ nhận ra.
  newAnswerId: string | null
  onAccept: (answerId: string) => void
  onDeleted: (answerId: string) => void
  onLoginRequired: () => void
  onVoteChanged: (answerId: string, vote: VoteState) => void
  onPageChange: (page: number) => void
  onReplyCreated: (answer: Answer) => void
  onUpdated: (answer: Answer) => void
}

const formatDateTime = (value: string) => formatDate(value, { dateStyle: 'medium', timeStyle: 'short' })

// Border colour of an answer card: green when accepted, light blue for a reply, grey otherwise.
const getAnswerBorderColor = (answer: Answer) => {
  if (answer.isAccepted) return 'var(--color-solved)'
  if (answer.parentAnswerId) return 'var(--color-primary-border)'
  return 'divider'
}

const newAnswerGlow = keyframes`
  from { background-color: var(--color-primary-soft); }
`

// Style of the answer text. The HTML comes from the server, so its links and paragraphs are styled from here.
const answerBodySx = {
  mt: 2,
  color: 'text.primary',
  fontSize: '0.875rem',
  lineHeight: '1.75rem',
  '& a': { color: 'primary.main', textDecoration: 'underline' },
  '& p': { mb: 1.5 },
  '& p:last-child': { mb: 0 },
} as const

export const AnswerList = ({
  acceptingAnswerId,
  canAcceptAnswers,
  data,
  listKey,
  isLocked,
  newAnswerId,
  onAccept,
  onDeleted,
  onLoginRequired,
  onVoteChanged,
  onPageChange,
  onReplyCreated,
  onUpdated,
}: AnswerListProps) => {
  const { t } = useTranslation(['answers', 'common'])
  const writes = useAnswerWrites()
  const { user } = useAuth()
  const [editing, setEditing] = useState<Answer | null>(null)
  const [deleting, setDeleting] = useState<Answer | null>(null)
  const [isDeleting, setIsDeleting] = useState(false)
  const [actionError, setActionError] = useState<string | null>(null)
  const [replyingTo, setReplyingTo] = useState<Answer | null>(null)
  const [scoringAnswerId, setScoringAnswerId] = useState<string | null>(null)

  // The vote ▲ ▼ for the answer (it counts for the score and the reputation of its author).
  const voteForAnswer = async (answer: Answer, direction: VoteDirection) => {
    if (!user) { onLoginRequired(); return }
    if (scoringAnswerId !== null || user.id === answer.author.id) return
    setScoringAnswerId(answer.id)
    setActionError(null)
    try {
      onVoteChanged(answer.id, await setAnswerVote(answer.topicId, answer.id, getNextVote(answer.myVote, direction)))
    } catch (requestError) {
      if (requestError instanceof ApiError && requestError.status === 401) onLoginRequired()
      setActionError(requestError instanceof ApiError ? requestError.message : t('list.voteError'))
    } finally {
      setScoringAnswerId(null)
    }
  }

  const confirmDelete = async () => {
    if (!deleting || isDeleting) return
    setIsDeleting(true); setActionError(null)
    try { await writes.remove(deleting.topicId, deleting.id); onDeleted(deleting.id); setDeleting(null) }
    catch (requestError) { setActionError(requestError instanceof ApiError ? requestError.message : t('list.deleteError')); setDeleting(null) }
    finally { setIsDeleting(false) }
  }
  if (data.items.length === 0) {
    return (
      <Box sx={{ px: 3, py: 5, textAlign: 'center', border: 1, borderStyle: 'dashed', borderColor: 'var(--color-border-strong)', borderRadius: 2, bgcolor: 'background.paper' }}>
        <Typography component="h3" sx={{ color: 'text.primary', fontWeight: 700 }}>{t('list.emptyTitle')}</Typography>
        <Typography color="text.secondary" sx={{ mt: 1 }} variant="body2">
          {isLocked
            ? t('list.lockedEmpty')
            : t('list.beFirst')}
        </Typography>
      </Box>
    )
  }

  return (
    <>
      {actionError && <Alert role="alert" severity="error" sx={{ mb: 2 }}>{actionError}</Alert>}
      <Box sx={{ display: 'grid', gap: 2 }}>
        {/* Câu bị xóa mờ đi rồi các câu dưới dồn lên. Đổi trang hoặc cách sắp xếp thì hiện ngay, không chạy hiệu ứng. */}
        <AnimatePresence key={listKey} mode="popLayout">
          {data.items.map((answer) => (
            <m.div
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, scale: 0.97 }}
              initial={answer.id === newAnswerId ? { opacity: 0, y: 24 } : false}
              key={answer.id}
              layout="position"
              style={{ minWidth: 0 }}
              transition={{ duration: 0.25 }}
            >
              <Box
                component="article"
                id={`answer-${answer.id}`}
                sx={{
                  minWidth: 0,
                  scrollMarginTop: '128px',
                  p: { xs: 2.5, sm: 3 },
                  border: 1,
                  borderColor: getAnswerBorderColor(answer),
                  borderRadius: 2,
                  bgcolor: 'background.paper',
                  animation: answer.id === newAnswerId ? `${newAnswerGlow} 2.5s ease-out` : undefined,
                  ml: answer.parentAnswerId ? { xs: 1.5, sm: 4 } : 0,
                }}
              >
                <Stack component="header" direction="row" sx={{ flexWrap: 'wrap', alignItems: 'center', columnGap: 1, rowGap: 0.5, color: 'text.secondary', fontSize: '0.875rem' }}>
                  <MuiLink
                    component={Link}
                    sx={{ color: 'text.primary', fontWeight: 700, '&:hover': { color: 'primary.main' } }}
                    to={appRoutes.member(answer.author.id)}
                    underline="none"
                  >
                    {answer.author.displayName}
                  </MuiLink>
                  <span aria-hidden="true">·</span>
                  <time dateTime={answer.createdAtUtc}>{formatDateTime(answer.createdAtUtc)}</time>
                  {answer.updatedAtUtc && <Typography component="span" sx={{ fontSize: '0.75rem' }} title={formatDateTime(answer.updatedAtUtc)}>{t('list.edited')}</Typography>}
                  {answer.isAccepted && (
                    <Chip label={t('list.accepted')} size="small" sx={{ bgcolor: 'success.light', color: 'success.main', fontWeight: 700 }} />
                  )}
                  {answer.replyingTo && <Typography component="span" sx={{ fontSize: '0.75rem' }}>{t('list.replyingTo', { name: answer.replyingTo.displayName })}</Typography>}
                </Stack>
                <RichHtml
                  className="reading-content"
                  html={answer.bodyHtml}
                  sx={answerBodySx}
                />
                <Stack direction="row" sx={{ mt: 2, pt: 2, flexWrap: 'wrap', alignItems: 'center', gap: 1.5, borderTop: 1, borderColor: 'divider' }}>
                  <VoteControl
                    disabledReason={user?.id === answer.author.id ? t('list.ownVote') : undefined}
                    isBusy={scoringAnswerId === answer.id}
                    myVote={answer.myVote}
                    onVote={(direction) => void voteForAnswer(answer, direction)}
                    score={answer.score}
                    scoreHidden={answer.scoreHidden}
                    subject={t('list.voteSubject')}
                  />
                  {canAcceptAnswers && answer.parentAnswerId === null && !answer.isAccepted && (
                    <IconActionButton disabled={acceptingAnswerId !== null} icon={<CheckCircleIcon />} label={t('list.accept')} loading={acceptingAnswerId === answer.id} onClick={() => onAccept(answer.id)} />
                  )}
                  {!isLocked && <IconActionButton icon={<ReplyIcon />} label={t('list.reply')} onClick={() => user ? setReplyingTo(answer) : onLoginRequired()} variant="text" />}
                  <ReportAction targetId={answer.id} targetType="answer" />
                  {user?.id === answer.author.id && <>
                    <IconActionButton icon={<PencilIcon />} label={t('list.edit')} onClick={() => setEditing(answer)} variant="text" />
                    <IconActionButton icon={<TrashIcon />} label={t('list.delete')} onClick={() => setDeleting(answer)} tone="danger" variant="text" />
                  </>}
                </Stack>
                {replyingTo?.id === answer.id && <Box sx={{ mt: 2 }}><AnswerForm parentAnswer={answer} topicId={answer.topicId} onCancel={() => setReplyingTo(null)} onCreated={(created) => { setReplyingTo(null); onReplyCreated(created) }} /></Box>}
              </Box>
            </m.div>
          ))}
        </AnimatePresence>
      </Box>

      {data.totalPages > 1 && (
        <Stack aria-label={t('list.pagination')} component="nav" direction="row" sx={{ mt: 2.5, flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 2 }}>
          <Button disabled={data.page <= 1} onClick={() => onPageChange(data.page - 1)} variant="outlined">{t('common:pager.previous')}</Button>
          <Typography color="text.secondary" component="span" variant="body2">{t('common:pager.position', { page: data.page, totalPages: data.totalPages })}</Typography>
          <Button disabled={data.page >= data.totalPages} onClick={() => onPageChange(data.page + 1)} variant="outlined">{t('common:pager.next')}</Button>
        </Stack>
      )}
      {editing && <AnswerEditDialog answer={editing} onClose={() => setEditing(null)} onUpdated={(answer) => { onUpdated(answer); setEditing(null) }} />}
      <ConfirmDialog confirmLabel={t('list.deleteConfirm')} description={t('list.deleteDescription')} isBusy={isDeleting} isOpen={deleting !== null} onCancel={() => setDeleting(null)} onConfirm={() => void confirmDelete()} title={t('list.deleteTitle')} />
    </>
  )
}
