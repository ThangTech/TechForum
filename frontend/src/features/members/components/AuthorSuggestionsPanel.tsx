import Button from '@mui/material/Button'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { useAuthorSuggestionsPanel, useSuggestedAuthorFollow } from '../hooks/authorSuggestions'
import type { AuthorSuggestion } from '../types/authorSuggestions'
import { UserAvatar } from './UserAvatar'
import '../styles/suggestions.css'
import { useTranslation } from 'react-i18next'

interface SuggestionRowProps {
  author: AuthorSuggestion
  isFollowing: boolean
  onFollowChange: (authorId: string, isFollowing: boolean) => void
}

const SuggestionRow = ({ author, isFollowing, onFollowChange }: SuggestionRowProps) => {
  const { t } = useTranslation('members')
  const follow = useSuggestedAuthorFollow(author.id, isFollowing, onFollowChange)

  return (
    <li className="author-suggestion">
      <UserAvatar avatarUrl={author.avatarUrl} displayName={author.displayName} />
      <div className="author-suggestion__body">
        <Link className="author-suggestion__name" to={appRoutes.member(author.id)}>{author.displayName}</Link>
        <p className="author-suggestion__reason">{author.reason}</p>
        {follow.error && <p className="author-suggestion__error" role="alert">{follow.error}</p>}
      </div>
      <Button
        aria-label={t(isFollowing ? 'suggestions.unfollowLabel' : 'suggestions.followLabel', { name: author.displayName })}
        loading={follow.isBusy}
        onClick={() => void follow.toggle()}
        size="small"
        sx={{ flexShrink: 0, minWidth: 0, px: 1, fontSize: '0.75rem' }}
        variant={isFollowing ? 'outlined' : 'contained'}
      >
        {isFollowing ? t('suggestions.following') : t('suggestions.follow')}
      </Button>
    </li>
  )
}

// Cột phải trang chủ: 3 tác giả hợp với sở thích đọc của bạn (khách: tác giả nổi bật), nút "Đổi" sang nhóm khác.
export const AuthorSuggestionsPanel = () => {
  const { t } = useTranslation(['members', 'common'])
  const panel = useAuthorSuggestionsPanel()

  // Không có ai để gợi ý thì không chiếm chỗ ở cột phải.
  if (panel.isEmpty) return null

  return (
    <section aria-labelledby="author-suggestions-title" className="author-suggestions">
      <div className="author-suggestions__header">
        <h2 id="author-suggestions-title">{t('suggestions.title')}</h2>
        {panel.canShowOthers && (
          <button className="author-suggestions__shuffle" onClick={panel.showOthers} type="button">
            <svg aria-hidden="true" fill="none" height="14" stroke="currentColor" strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" viewBox="0 0 24 24" width="14">
              <path d="M21 12a9 9 0 1 1-3-6.7L21 8" /><path d="M21 3v5h-5" />
            </svg>
            {t('suggestions.shuffle')}
          </button>
        )}
      </div>
      {panel.isLoading && <p className="author-suggestions__state" role="status">{t('suggestions.loading')}</p>}
      {!panel.isLoading && panel.error && (
        <div className="author-suggestions__state" role="alert">
          <p>{panel.error}</p>
          <Button onClick={panel.retry} size="small" variant="outlined">{t('common:retry')}</Button>
        </div>
      )}
      {!panel.isLoading && !panel.error && (
        <ul aria-live="polite" className="author-suggestions__list">
          {panel.visible.map((author) => (
            <SuggestionRow
              author={author}
              isFollowing={panel.isFollowing(author.id)}
              key={author.id}
              onFollowChange={panel.setFollowing}
            />
          ))}
        </ul>
      )}
    </section>
  )
}
