import Chip from '@mui/material/Chip'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { ViewIcon } from '../../../shared/components/StatIcons'
import type { PublicProfile } from '../types/profiles'
import { useTranslation } from 'react-i18next'
import { formatDate as formatLocalDate, formatNumber } from '../../../shared/i18n/format'

const formatDate = (value: string) => formatLocalDate(value, { dateStyle: 'long' })

const UpvoteIcon = () => (
  <svg aria-hidden="true" fill="none" height="16" viewBox="0 0 24 24" width="16">
    <path d="M7 10v10H4V10h3Zm3 10h7.2a2 2 0 0 0 2-1.6l1.3-6.4a2 2 0 0 0-2-2.4H14l.7-3.6a1.8 1.8 0 0 0-3.3-1.2L7 10v10" stroke="currentColor" strokeLinejoin="round" strokeWidth="2" />
  </svg>
)

const ReputationIcon = () => (
  <svg aria-hidden="true" fill="none" height="16" viewBox="0 0 24 24" width="16">
    <path d="m4 16 5-5 4 4 7-7M15 8h5v5" stroke="currentColor" strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" />
  </svg>
)

// Cột phải của trang cá nhân: thành tích, theo dõi, danh hiệu, kỹ năng và ngày tham gia.
export const ProfileSidebar = ({ profile }: { profile: PublicProfile }) => {
  const { t } = useTranslation('members')
  return (
    <aside aria-label={t('sidebar.label')} className="profile-sidebar">
      <section aria-labelledby="profile-achievements" className="profile-card">
        <h2 className="profile-card__title" id="profile-achievements">{t('sidebar.achievements')}</h2>
        <ul className="profile-achievements">
          <li>
            <span aria-hidden="true" className="profile-achievements__icon"><UpvoteIcon /></span>
            {t('sidebar.upvotes')} <strong>{formatNumber(profile.receivedUpvoteCount)}</strong>
          </li>
          <li>
            <span aria-hidden="true" className="profile-achievements__icon"><ViewIcon /></span>
            {t('sidebar.views')} <strong>{formatNumber(profile.totalViewCount)}</strong>
          </li>
          <li>
            <span aria-hidden="true" className="profile-achievements__icon"><ReputationIcon /></span>
            {t('sidebar.reputation')} <strong>{formatNumber(profile.reputation)}</strong>
          </li>
        </ul>
      </section>

      <nav aria-label={t('sidebar.follow')} className="profile-card profile-follow">
        <Link to={appRoutes.following(profile.id)}>
          <span>{t('sidebar.following')}</span>
          <strong>{formatNumber(profile.followingCount)}</strong>
        </Link>
        <Link to={appRoutes.followers(profile.id)}>
          <span>{t('sidebar.followers')}</span>
          <strong>{formatNumber(profile.followerCount)}</strong>
        </Link>
      </nav>

      {(profile.badges.length > 0 || profile.skills.length > 0) && (
        <section className="profile-card">
          {profile.badges.length > 0 && (
            <>
              <h2 className="profile-card__title">{t('sidebar.badges')}</h2>
              <div className="profile-card__chips">
                {profile.badges.map((badge) => (
                  <Chip
                    key={badge.code}
                    label={badge.name}
                    size="small"
                    sx={{ bgcolor: 'var(--color-question-soft)', color: 'var(--color-question)', borderColor: 'var(--color-question-border)', fontWeight: 700 }}
                    title={badge.description}
                    variant="outlined"
                  />
                ))}
              </div>
            </>
          )}
          {profile.skills.length > 0 && (
            <>
              <h2 className="profile-card__title">{t('sidebar.skills')}</h2>
              <div className="profile-card__chips">
                {profile.skills.map((skill) => (
                  <Chip
                    clickable
                    component={Link}
                    key={skill.tagId}
                    label={skill.topicCount > 0 ? `#${skill.name} · ${skill.topicCount}` : `#${skill.name}`}
                    size="small"
                    sx={{ bgcolor: 'primary.light', color: 'primary.main', fontWeight: 700 }}
                    to={appRoutes.skill(skill.tagId)}
                  />
                ))}
              </div>
            </>
          )}
        </section>
      )}

      <dl className="profile-card profile-facts">
        <div>
          <dt>{t('sidebar.articles')}</dt>
          <dd>{formatNumber(profile.articleCount)}</dd>
        </div>
        <div>
          <dt>{t('sidebar.questions')}</dt>
          <dd>{formatNumber(profile.questionCount)}</dd>
        </div>
        <div>
          <dt>{t('sidebar.joined')}</dt>
          <dd>{formatDate(profile.joinedAtUtc)}</dd>
        </div>
      </dl>
    </aside>
  )
}
