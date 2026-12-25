import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Chip from '@mui/material/Chip'
import MenuItem from '@mui/material/MenuItem'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import type { Answer, AnswerPage, AnswerSort } from '../types/answers'
import { ApiError } from '../../../shared/api/client'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import { useAuth } from '../../auth/hooks/authState'
import { answerKeys, useAnswers, useAnswerWrites } from '../hooks/answers'
import { isInitialLoading } from '../../../shared/query/status'
import { topicKeys } from '../../topics/hooks/topics'
import { useUserScope } from '../../auth/hooks/userScope'
import { openAuthDialog } from '../../auth/store/authDialogStore'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { AnswerForm } from './LazyAnswerForms'
import { AnswerList } from './AnswerList'
import { isGuid } from '../../../shared/utils/ids'
import { usePageParam } from '../../../shared/hooks/usePageParam'
import { useTranslation } from 'react-i18next'

interface DiscussionSectionProps {
  isLocked: boolean
  topicAuthorId: string
  topicId: string
  topicType: 'article' | 'question'
  // id của phần thảo luận, để nơi khác (thanh hành động) cuộn tới.
  sectionId?: string
  // Báo số câu trả lời và phản hồi mỗi khi nó đổi (thanh hành động hiện số này).
  onTotalChange?: (total: number) => void
}

const PAGE_SIZE = 20

// The order of the answers is in the address (?answerSort=). Anything unknown gives the default order; the old
// "helpful" order of shared links is now the score order.
const readSort = (value: string | null): AnswerSort => (value === 'helpful' || value === 'score' ? 'score' : 'oldest')

export const DiscussionSection = ({
  isLocked,
  topicAuthorId,
  topicId,
  topicType,
  sectionId,
  onTotalChange,
}: DiscussionSectionProps) => {
  const { t } = useTranslation('answers')
  const writes = useAnswerWrites()
  const { user } = useAuth()
  const location = useLocation()
  const navigate = useNavigate()
  const page = usePageParam('answerPage')
  const sort = readSort(new URLSearchParams(location.search).get('answerSort'))
  const answerHash = /^#answer-([0-9a-fA-F-]{36})$/.exec(location.hash)
  const aroundAnswerId = isGuid(answerHash?.[1]) ? answerHash![1].toLowerCase() : undefined
  const queryClient = useQueryClient()
  const { scope } = useUserScope()
  const [successMessage, setSuccessMessage] = useState<string | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const [newAnswerId, setNewAnswerId] = useState<string | null>(null)
  const canAcceptAnswers = user?.id === topicAuthorId && topicType === 'question'

  const pageParams = { page, pageSize: PAGE_SIZE, aroundAnswerId, sort }
  const answersQuery = useAnswers(topicId, pageParams)
  const data = answersQuery.data ?? null
  const isLoading = isInitialLoading(answersQuery)
  const requestError = answersQuery.error
  const isTargetUnavailable = aroundAnswerId !== undefined &&
    requestError instanceof ApiError && requestError.status === 404
  const error = requestError === null ? null : getActionError(requestError, t('discussion.loadError'))
  const totalItems = data?.totalItems
  useEffect(() => {
    if (totalItems !== undefined) onTotalChange?.(totalItems)
  }, [onTotalChange, totalItems])

  // Change the answers on the page that is shown, without asking the server again.
  const patchAnswers = (update: (current: AnswerPage) => AnswerPage) => {
    queryClient.setQueryData<AnswerPage>(
      answerKeys.page(scope, topicId, pageParams),
      (current) => current ? update(current) : current,
    )
  }

  // Load every page of these answers again, for example after a new answer or a delete.
  const refreshAnswers = () => {
    void queryClient.invalidateQueries({ queryKey: answerKeys.all(scope, topicId) })
    // Topic lists show the number of answers of each topic.
    void queryClient.invalidateQueries({ queryKey: topicKeys.lists })
  }

  const acceptMutation = useMutation({
    mutationFn: (answerId: string) => writes.accept(topicId, answerId),
    onSuccess: (_answer, answerId) => {
      patchAnswers((current) => ({
        ...current,
        items: current.items.map((answer) => ({ ...answer, isAccepted: answer.id === answerId })),
      }))
      setSuccessMessage(t('discussion.accepted'))
    },
  })
  const acceptingAnswerId = acceptMutation.isPending ? acceptMutation.variables : null

  // The server can answer with another page than the one asked for, for example when the
  // page number is too high or a linked answer is on a different page. The address follows it.
  useEffect(() => {
    if (!data) return
    if (!aroundAnswerId && data.totalPages > 0 && data.page > data.totalPages) {
      const search = new URLSearchParams(location.search)
      search.set('answerPage', String(data.totalPages))
      void navigate({ pathname: location.pathname, search: `?${search}` }, { replace: true })
      return
    }
    if (data.page !== page) {
      const search = new URLSearchParams(location.search)
      search.set('answerPage', String(data.page))
      void navigate({ pathname: location.pathname, search: `?${search}`, hash: aroundAnswerId ? `#answer-${aroundAnswerId}` : undefined }, { replace: true })
    }
  }, [aroundAnswerId, data, location.pathname, location.search, navigate, page])

  useEffect(() => {
    if (isLoading || error || !aroundAnswerId || !data?.items.some((answer) => answer.id === aroundAnswerId)) return
    document.getElementById(`answer-${aroundAnswerId}`)?.scrollIntoView({ block: 'start' })
  }, [aroundAnswerId, data, error, isLoading])

  const changePage = (nextPage: number, answerId?: string) => {
    setNewAnswerId(answerId ?? null)
    const search = new URLSearchParams(location.search)
    if (nextPage === 1) search.delete('answerPage')
    else search.set('answerPage', String(nextPage))
    let hash = location.hash
    if (answerId !== undefined) hash = `#answer-${answerId}`
    else if (answerHash) hash = ''
    void navigate({ pathname: location.pathname, search: search.toString(), hash })
  }

  const handleCreated = (answer: Answer) => {
    const nextTotalItems = (data?.totalItems ?? 0) + 1
    const lastPage = Math.max(1, Math.ceil(nextTotalItems / PAGE_SIZE))
    setSuccessMessage(answer.parentAnswerId ? t('discussion.replyPosted') : t('discussion.answerPosted'))
    changePage(lastPage, answer.id)
    refreshAnswers()
  }

  const changeSort = (nextSort: AnswerSort) => {
    setNewAnswerId(null)
    const search = new URLSearchParams(location.search)
    search.delete('answerPage')
    if (nextSort === 'oldest') search.delete('answerSort')
    else search.set('answerSort', nextSort)
    void navigate({ pathname: location.pathname, search: search.toString(), hash: answerHash ? '' : location.hash })
  }

  const handleAccept = async (answerId: string) => {
    if (acceptingAnswerId !== null) return

    setActionError(null)
    setSuccessMessage(null)
    try {
      await acceptMutation.mutateAsync(answerId)
    } catch (requestError) {
      if (requestError instanceof ApiError && requestError.status === 401) {
        openAuthDialog()
      }
      setActionError(getActionError(requestError, t('discussion.acceptError')))
    }
  }

  return (
    <Box aria-labelledby="discussion-title" component="section" id={sectionId} sx={{ mt: 4, scrollMarginTop: 'calc(24px + var(--header-height))' }}>
      <Stack direction="row" sx={{ mb: 2.5, flexWrap: 'wrap', alignItems: 'flex-end', justifyContent: 'space-between', gap: 1.5 }}>
        <Box>
          <Typography sx={{ color: 'primary.main', fontSize: '0.75rem', fontWeight: 700, letterSpacing: '0.14em', textTransform: 'uppercase' }}>{t('discussion.eyebrow')}</Typography>
          <Typography component="h2" id="discussion-title" sx={{ mt: 0.5, color: 'var(--color-heading)', fontSize: '1.5rem', fontWeight: 800 }}>
            {data
              ? t(topicType === 'question' ? 'discussion.answers' : 'discussion.replies', { count: data.totalItems })
              : t('discussion.fallbackTitle')}
          </Typography>
        </Box>
        <TextField
          fullWidth={false}
          label={t('discussion.sort')}
          onChange={(event) => changeSort(readSort(event.target.value))}
          select
          size="small"
          sx={{ minWidth: 190 }}
          value={sort}
        >
          <MenuItem value="oldest">{t('discussion.oldest')}</MenuItem>
          <MenuItem value="score">{t('discussion.score')}</MenuItem>
        </TextField>
        {isLocked && (
          <Chip label={t('discussion.locked')} size="small" sx={{ bgcolor: 'var(--color-loading)', color: 'text.secondary', fontWeight: 700 }} />
        )}
      </Stack>

      {!isLocked && user && <AnswerForm onCreated={handleCreated} topicId={topicId} />}

      {!isLocked && !user && (
        <Stack
          direction={{ xs: 'column', sm: 'row' }}
          sx={{ p: 2.5, gap: 2.5, alignItems: { sm: 'center' }, justifyContent: 'space-between', border: 1, borderColor: 'var(--color-primary-border)', borderRadius: 2, bgcolor: 'primary.light' }}
        >
          <Typography sx={{ color: 'text.primary', fontSize: '0.875rem', lineHeight: '1.5rem' }}>{t('discussion.signInHint')}</Typography>
          <Box>
            <Button onClick={() => openAuthDialog()} variant="contained">{t('discussion.write')}</Button>
          </Box>
        </Stack>
      )}

      {successMessage && <Alert role="status" severity="success" sx={{ mt: 2 }}>{successMessage}</Alert>}
      {actionError && <Alert role="alert" severity="error" sx={{ mt: 2 }}>{actionError}</Alert>}

      <Box sx={{ mt: 2.5 }}>
        <AsyncStatePanel
          error={error}
          isLoading={isLoading}
          loadingText={t('discussion.loading')}
          onRetry={() => void answersQuery.refetch()}
        />
        {!isLoading && isTargetUnavailable && (
          <Box sx={{ mt: 1.5 }}>
            <Button onClick={() => changePage(1)} variant="outlined">{t('discussion.showAll')}</Button>
          </Box>
        )}
        {!isLoading && !error && data && (
          <AnswerList
            acceptingAnswerId={acceptingAnswerId}
            canAcceptAnswers={canAcceptAnswers}
            data={data}
            isLocked={isLocked}
            listKey={`${sort}-${data.page}`}
            newAnswerId={newAnswerId}
            onAccept={(answerId) => void handleAccept(answerId)}
            onDeleted={() => {
              const lastPage = Math.max(1, Math.ceil((data.totalItems - 1) / PAGE_SIZE))
              changePage(Math.min(data.page, lastPage))
              refreshAnswers()
              setSuccessMessage(t('discussion.deleted'))
            }}
            onLoginRequired={() => openAuthDialog()}
            onVoteChanged={(answerId, vote) => {
              patchAnswers((current) => ({
                ...current,
                items: current.items.map((answer) => answer.id === answerId ? { ...answer, ...vote } : answer),
              }))
              // With the "highest score" order, the new score can move the answer to another place.
              if (sort === 'score') refreshAnswers()
            }}
            onPageChange={changePage}
            onReplyCreated={handleCreated}
            onUpdated={(updated) => {
              patchAnswers((current) => ({ ...current, items: current.items.map((answer) => answer.id === updated.id ? updated : answer) }))
              setSuccessMessage(t('discussion.updated'))
            }}
          />
        )}
      </Box>
    </Box>
  )
}
