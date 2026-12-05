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

const tabs: [ProfileTab, string][] = [['articles', 'Bài viết'], ['questions', 'Câu hỏi'], ['answers', 'Câu trả lời']]
const sorts: [ProfileSort, string][] = [['latest', 'Mới nhất'], ['top', 'Nổi bật']]

const emptyText = (tab: ProfileTab, isOwnProfile: boolean) => {
  const what = tab === 'articles' ? 'bài viết' : tab === 'questions' ? 'câu hỏi' : 'câu trả lời'
  return isOwnProfile ? `Bạn chưa có ${what} công khai.` : `Thành viên chưa có ${what} công khai.`
}

const AnswerItem = ({ answer }: { answer: MemberAnswer }) => (
  <li className="profile-answer">
    <Link className="profile-answer__topic" to={`${appRoutes.topic(answer.topicId)}#answer-${answer.id}`}>
      {answer.isReply ? 'Phản hồi trong: ' : 'Trả lời: '}{answer.topicTitle}
    </Link>
    {answer.excerpt && <p className="profile-answer__excerpt">{answer.excerpt}</p>}
    <div className="profile-answer__meta">
      <time dateTime={answer.createdAtUtc} title={new Date(answer.createdAtUtc).toLocaleString('vi-VN')}>
        {formatTimeAgo(answer.createdAtUtc)}
      </time>
      <span title={answer.scoreHidden ? 'Điểm được ẩn trong 2 giờ đầu' : 'Điểm bình chọn'}>
        ▲ {answer.scoreHidden ? '•' : formatCompactCount(answer.score)}<span className="sr-only"> điểm</span>
      </span>
      {answer.isAccepted && <span className="profile-answer__accepted">✓ Được chấp nhận</span>}
    </div>
  </li>
)

// Phần nội dung của trang cá nhân: tab Bài viết / Câu hỏi / Câu trả lời (kèm số lượng), sắp xếp Mới nhất / Nổi bật
// và nút Xem thêm.
export const ProfileContent = ({ profile, isOwnProfile }: { profile: PublicProfile; isOwnProfile: boolean }) => {
  const content = useProfileContent(profile)
  const error = content.error ? getErrorMessage(content.error, 'Không thể tải nội dung.') : null
  const isEmpty = !content.isLoading && !error && content.topics.length === 0 && content.answers.length === 0

  return (
    <section aria-label="Nội dung của thành viên" className="profile-content">
      <Tabs
        aria-label="Loại nội dung"
        onChange={(_, value: ProfileTab) => content.changeTab(value)}
        sx={{ px: 1, borderBottom: 1, borderColor: 'divider' }}
        value={content.tab}
        variant="scrollable"
      >
        {tabs.map(([value, label]) => (
          <Tab
            key={value}
            label={<span>{label} <span className="profile-content__count">{formatCompactCount(content.counts[value])}</span></span>}
            sx={{ minWidth: { xs: 0, sm: 90 }, px: { xs: 1.5, sm: 2 }, color: 'text.secondary', '&.Mui-selected': { color: 'primary.main' } }}
            value={value}
          />
        ))}
      </Tabs>
      <div aria-label="Sắp xếp" className="profile-content__sorts" role="group">
        {sorts.map(([value, label]) => (
          <button
            aria-pressed={content.sort === value}
            className="profile-content__sort"
            key={value}
            onClick={() => content.changeSort(value)}
            type="button"
          >
            {label}
          </button>
        ))}
      </div>

      {content.isLoading && <p className="profile-content__state" role="status">Đang tải…</p>}
      {error && (
        <p className="profile-content__state">
          {error}{' '}
          <button className="side-panel__retry" onClick={content.retry} type="button">Thử lại</button>
        </p>
      )}
      {isEmpty && (
        <div className="profile-content__state">
          <p>{emptyText(content.tab, isOwnProfile)}</p>
          {isOwnProfile && content.tab !== 'answers' && (
            <Button component={Link} sx={{ mt: 1.5 }} to={`${appRoutes.write}?type=${content.tab === 'questions' ? 'question' : 'article'}`} variant="contained">
              {content.tab === 'questions' ? 'Đặt câu hỏi' : 'Viết bài'}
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
          <Button loading={content.isLoadingMore} onClick={content.loadMore} variant="outlined">Xem thêm</Button>
        </div>
      )}
    </section>
  )
}
