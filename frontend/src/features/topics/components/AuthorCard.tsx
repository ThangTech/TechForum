import Button from '@mui/material/Button'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { formatCompactCount } from '../../../shared/utils/formatCounts'
import { UserAvatar } from '../../members/components/UserAvatar'
import { useAuthorCard } from '../hooks/useAuthorCard'
import { useTranslation } from 'react-i18next'

interface Props {
  authorId: string
  // Tên lấy từ bài, để thẻ có chữ ngay khi hồ sơ còn đang tải.
  authorName: string
}

// Thẻ tác giả ở đầu cột phải: ảnh, tên, huy hiệu, ba con số và nút theo dõi.
export const AuthorCard = ({ authorId, authorName }: Props) => {
  const { t } = useTranslation('topics')
  const { profile, isOwnProfile, follow } = useAuthorCard(authorId)
  const name = profile?.displayName ?? authorName
  const stats = profile
    ? [
        { value: profile.publishedTopicCount, label: t('author.posts') },
        { value: profile.receivedUpvoteCount, label: t('author.likes') },
        { value: profile.followerCount, label: t('author.followers') },
      ]
    : []

  return (
    <section aria-label={t('author.label', { name })} className="side-panel author-card">
      <div className="author-card__head">
        <UserAvatar avatarUrl={profile?.avatarUrl ?? null} displayName={name} size="lg" />
        <div className="author-card__identity">
          <Link className="author-card__name" to={appRoutes.member(authorId)}>{name}</Link>
          {profile?.bio && <p className="author-card__bio">{profile.bio}</p>}
          {profile && profile.badges.length > 0 && (
            <ul aria-label={t('author.badges')} className="author-card__badges">
              {profile.badges.slice(0, 2).map((badge) => <li key={badge.code} title={badge.description}>{badge.name}</li>)}
            </ul>
          )}
        </div>
      </div>
      {profile && (
        <dl className="author-card__stats">
          {stats.map((stat) => (
            <div key={stat.label}>
              <dt>{stat.label}</dt>
              <dd>{formatCompactCount(stat.value)}</dd>
            </div>
          ))}
        </dl>
      )}
      <div className="author-card__actions">
        {profile && !isOwnProfile && (
          <Button loading={follow.isBusy} onClick={() => void follow.toggle()} variant={profile.isFollowedByViewer ? 'outlined' : 'contained'}>
            {profile.isFollowedByViewer ? t('author.following') : t('author.follow')}
          </Button>
        )}
        <Button component={Link} to={appRoutes.member(authorId)} variant="outlined">{t('author.viewProfile')}</Button>
      </div>
      {follow.error && <p className="side-panel__state" role="alert">{follow.error}</p>}
    </section>
  )
}
