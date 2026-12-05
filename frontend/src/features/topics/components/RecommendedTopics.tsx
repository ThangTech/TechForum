import Button from '@mui/material/Button'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { CommentIcon, ViewIcon } from '../../../shared/components/StatIcons'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { formatCompactCount, formatTimeAgo } from '../../../shared/utils/formatCounts'
import { useRecommendedTopics } from '../hooks/recommendedTopics'

interface Props {
  topicId: string
}

// Danh sách gọn cuối trang đọc bài: mỗi bài một dòng tiêu đề và một dòng số liệu, thẻ nằm bên phải.
export const RecommendedTopics = ({ topicId }: Props) => {
  const recommended = useRecommendedTopics(topicId)
  const error = recommended.error ? getErrorMessage(recommended.error, 'Không thể tải danh sách bài.') : null

  if (!recommended.isLoading && !error && recommended.items.length === 0) return null

  return (
    <section aria-labelledby="recommended-topics-title" className="recommended-topics">
      <h2 id="recommended-topics-title">Có thể bạn quan tâm</h2>
      {recommended.isLoading && <p className="recommended-topics__state" role="status">Đang tải…</p>}
      {error && (
        <p className="recommended-topics__state">
          {error}{' '}
          <button className="side-panel__retry" onClick={recommended.retry} type="button">Thử lại</button>
        </p>
      )}
      {recommended.items.length > 0 && (
        <ol className="recommended-topics__list">
          {recommended.items.map((topic) => (
            <li className="recommended-topics__item" key={topic.id}>
              <Link className="recommended-topics__title" to={appRoutes.topic(topic.id)}>{topic.title}</Link>
              <div className="recommended-topics__meta">
                <Link className="recommended-topics__author" to={appRoutes.member(topic.author.id)}>{topic.author.displayName}</Link>
                <time dateTime={topic.publishedAtUtc} title={new Date(topic.publishedAtUtc).toLocaleString('vi-VN')}>
                  {formatTimeAgo(topic.publishedAtUtc)}
                </time>
                <span className="topic-stat" title="Lượt xem"><ViewIcon />{formatCompactCount(topic.viewCount)}<span className="sr-only"> lượt xem</span></span>
                <span className="topic-stat" title={topic.scoreHidden ? 'Điểm được ẩn trong 2 giờ đầu' : 'Điểm bình chọn'}>
                  ▲ {topic.scoreHidden ? '•' : formatCompactCount(topic.score ?? 0)}
                  <span className="sr-only"> điểm</span>
                </span>
                {topic.discussion && (
                  <span className="topic-stat" title="Câu trả lời và phản hồi">
                    <CommentIcon />{formatCompactCount(topic.discussion.answerCount)}<span className="sr-only"> phản hồi</span>
                  </span>
                )}
                {topic.tags.length > 0 && (
                  <span className="recommended-topics__tags">
                    {topic.tags.slice(0, 3).map((tag) => (
                      <Link key={tag.id} to={`${appRoutes.search}?tagId=${tag.id}`}>{tag.name}</Link>
                    ))}
                  </span>
                )}
              </div>
            </li>
          ))}
        </ol>
      )}
      {recommended.hasMore && (
        <div className="recommended-topics__more">
          <Button loading={recommended.isLoadingMore} onClick={recommended.loadMore} variant="outlined">Xem thêm</Button>
        </div>
      )}
    </section>
  )
}
