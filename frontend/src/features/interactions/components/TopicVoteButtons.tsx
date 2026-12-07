import { ApiError } from '../../../shared/api/client'
import { openAuthDialog } from '../../auth/store/authDialogStore'
import { useAuth } from '../../auth/hooks/authState'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { useToast } from '../../../shared/feedback/toastState'
import { useSetTopicVote, useTopicVote } from '../hooks/votes'
import { RailButton } from './RailButton'
import { formatScore, getNextVote, type VoteDirection } from '../utils/voteLogic'
import { useTranslation } from 'react-i18next'

const Arrow = ({ direction }: { direction: VoteDirection }) => (
  <svg aria-hidden="true" fill="currentColor" height="18" viewBox="0 0 24 24" width="18">
    <path d={direction === 1 ? 'M12 5 3 17h18z' : 'M12 19 21 7H3z'} />
  </svg>
)

// ▲ điểm ▼ của bài, trong thanh hành động. Khách bấm thì được mời đăng nhập; tác giả không tự bình chọn được.
export const TopicVoteButtons = ({ topicId, authorId }: { topicId: string; authorId: string }) => {
  const { t } = useTranslation('interactions')
  const { user } = useAuth()
  const { showToast } = useToast()
  const voteQuery = useTopicVote(topicId)
  const setVote = useSetTopicVote(topicId)
  const state = voteQuery.data
  const myVote = state?.myVote ?? 0
  const ownReason = user?.id === authorId ? t('vote.ownTopic') : undefined
  const subject = t('vote.topicSubject')

  const vote = async (direction: VoteDirection) => {
    if (!user) { openAuthDialog(); return }
    if (!state || setVote.isPending) return
    try {
      await setVote.mutateAsync(getNextVote(state.myVote, direction))
    } catch (requestError) {
      if (requestError instanceof ApiError && requestError.status === 401) { openAuthDialog(); return }
      showToast(getErrorMessage(requestError, t('vote.error')) ?? t('vote.error'), 'error')
    }
  }

  const arrow = (direction: VoteDirection) => {
    const isOn = myVote === direction
    const label = direction === 1
      ? (isOn ? t('vote.upOff') : t('vote.up'))
      : (isOn ? t('vote.downOff') : t('vote.down'))
    // Phiếu chưa tốt tốn 1 điểm danh tiếng và cần tài khoản đủ ngày hoặc đủ điểm: nói trước khi bấm.
    const hint = direction === -1 && !isOn
      ? t('vote.downHint', { label })
      : label
    return (
      <RailButton
        disabled={Boolean(ownReason) || !state}
        hint={ownReason ?? hint}
        icon={<Arrow direction={direction} />}
        label={t('vote.labelFor', { label, subject })}
        loading={setVote.isPending}
        onClick={() => void vote(direction)}
        pressed={isOn}
        tone={direction === 1 ? 'up' : 'down'}
      />
    )
  }

  return (
    <div aria-label={t('vote.groupFor', { subject })} className="topic-rail__vote" role="group">
      {arrow(1)}
      <span
        aria-live="polite"
        className="topic-rail__score"
        data-vote={myVote === 1 ? 'up' : myVote === -1 ? 'down' : undefined}
        title={state?.scoreHidden ? t('vote.scoreHidden') : t('vote.score', { score: state?.score ?? 0 })}
      >
        {state?.scoreHidden ? t('vote.new') : formatScore(state?.score ?? 0)}
      </span>
      {arrow(-1)}
    </div>
  )
}
