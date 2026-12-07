import Button from '@mui/material/Button'
import Tab from '@mui/material/Tab'
import Tabs from '@mui/material/Tabs'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { formatCompactCount, formatTimeAgo } from '../../../shared/utils/formatCounts'
import { TopicSummaryItem } from '../../topics/components/TopicSummaryItem'
import { useProfileContent, type ProfileSort, type ProfileTab } from '../hooks/profileContent'
import type { MemberAnswer, PublicProfile } from '../types/profiles'
import { useTranslation } from 'react-i18next'
import { formatDateTime } from '../../../shared/i18n/format'

// Tên tab và cách sắp xếp nằm trong từ điển members (profileContent.tabs, profileContent.sorts).
const tabs: ProfileTab[] = ['articles', 'questions', 'answers']
const sorts: ProfileSort[] = ['latest', 'top']

const AnswerItem = ({ answer }: { answer: MemberAnswer }) => {
  const { t } = useTranslation(['members', 'topics'])
  return (
    <li className="profile-answer">
      <Link className="profile-answer__topic" to={`${appRoutes.topic(answer.topicId)}#answer-${answer.id}`}>
        {answer.isReply ? t('profileContent.replyIn') : t('profileContent.answerTo')}{answer.topicTitle}
      </Link>
      {answer.excerpt && <p className="profile-answer__excerpt">{answer.excerpt}</p>}
      <div className="profile-answer__meta">
        <time dateTime={answer.createdAtUtc} title={formatDateTime(answer.createdAtUtc)}>
          {formatTimeAgo(answer.createdAtUtc)}
        </time>
        <span title={answer.scoreHidden ? t('topics:stats.scoreHiddenTitle') : t('topics:stats.score')}>
          ▲ {answer.scoreHidden ? '•' : formatCompactCount(answer.score)}<span className="sr-only"> {t('topics:stats.scoreUnit')}</span>
        </span>
        {answer.isAccepted && <span className="profile-answer__accepted">{t('profileContent.accepted')}</span>}
      </div>
    </li>
  )
}

// Phần nội dung của trang cá nhân: tab Bài viết / Câu hỏi / Câu trả lời (kèm số lượng), sắp xếp Mới nhất / Nổi bật
// và nút Xem thêm.
export const ProfileContent = ({ profile, isOwnProfile }: { profile: PublicProfile; isOwnProfile: boolean }) => {
  const { t } = useTranslation(['members', 'common'])
  const content = useProfileContent(profile)
  const error = content.error ? getErrorMessage(content.error, t('profileContent.loadError')) : null
  const isEmpty = !content.isLoading && !error && content.topics.length === 0 && content.answers.length === 0

  return (
    <section aria-label={t('profileContent.label')} className="profile-content">
      <Tabs
        aria-label={t('profileContent.typeLabel')}
        onChange={(_, value: ProfileTab) => content.changeTab(value)}
        sx={{ px: 1, borderBottom: 1, borderColor: 'divider' }}
        value={content.tab}
        variant="scrollable"
      >
        {tabs.map((value) => (
          <Tab
            key={value}
            label={<span>{t(`profileContent.tabs.${value}`)} <span className="profile-content__count">{formatCompactCount(content.counts[value])}</span></span>}
            sx={{ minWidth: { xs: 0, sm: 90 }, px: { xs: 1.5, sm: 2 }, color: 'text.secondary', '&.Mui-selected': { color: 'primary.main' } }}
            value={value}
          />
        ))}
      </Tabs>
      <div aria-label={t('profileContent.sortLabel')} className="profile-content__sorts" role="group">
        {sorts.map((value) => (
          <button
            aria-pressed={content.sort === value}
            className="profile-content__sort"
            key={value}
            onClick={() => content.changeSort(value)}
            type="button"
          >
            {t(`profileContent.sorts.${value}`)}
          </button>
        ))}
      </div>

      {content.isLoading && <p className="profile-content__state" role="status">{t('profileContent.loading')}</p>}
      {error && (
        <p className="profile-content__state">
          {error}{' '}
          <button className="side-panel__retry" onClick={content.retry} type="button">{t('common:retry')}</button>
        </p>
      )}
      {isEmpty && (
        <div className="profile-content__state">
          <p>{t(isOwnProfile ? 'profileContent.emptyOwn' : 'profileContent.emptyOther', { what: t(`profileContent.what.${content.tab}`) })}</p>
          {isOwnProfile && content.tab !== 'answers' && (
            <Button component={Link} sx={{ mt: 1.5 }} to={`${appRoutes.write}?type=${content.tab === 'questions' ? 'question' : 'article'}`} variant="contained">
              {content.tab === 'questions' ? t('profileContent.ask') : t('profileContent.write')}
            </Button>
          )}
        </div>
      )}
      {content.topics.length > 0 && (
        <ul className="profile-content__list">
          {content.topics.map((topic) => (
            <li className="profile-content__item" key={topic.id}>
              <TopicSummaryItem showAuthor={false} topic={topic} />
            </li>
          ))}
        </ul>
      )}
      {content.answers.length > 0 && (
        <ul className="profile-content__list">
          {content.answers.map((answer) => <AnswerItem answer={answer} key={answer.id} />)}
        </ul>
      )}
      {content.hasMore && (
        <div className="profile-content__more">
          <Button loading={content.isLoadingMore} onClick={content.loadMore} variant="outlined">{t('profileContent.more')}</Button>
        </div>
      )}
    </section>
  )
}
