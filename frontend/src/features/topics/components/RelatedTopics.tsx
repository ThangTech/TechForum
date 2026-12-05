import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { formatCompactCount } from '../../../shared/utils/formatCounts'
import { useRelatedTopics } from '../hooks/relatedTopics'

interface Props {
  topicId: string
}

// Bài liên quan ở cột phải: cùng thẻ hoặc cùng chuyên mục, mỗi bài một tiêu đề và một dòng số liệu.
export const RelatedTopics = ({ topicId }: Props) => {
  const relatedQuery = useRelatedTopics(topicId)
  const items = relatedQuery.data ?? []
  const isLoading = isInitialLoading(relatedQuery)
  const error = getErrorMessage(relatedQuery.error, 'Không thể tải bài liên quan.')

  // Không có gì để gợi ý thì bỏ cả khung, cột phải gọn hơn.
  if (!isLoading && !error && items.length === 0) return null

  return (
    <section aria-labelledby="related-topics-title" className="side-panel related-topics">
      <h2 className="side-panel__title" id="related-topics-title">Bài liên quan</h2>
      {isLoading && <p className="side-panel__state" role="status">Đang tải…</p>}
      {!isLoading && error && (
        <p className="side-panel__state">
          {error}{' '}
          <button className="side-panel__retry" onClick={() => void relatedQuery.refetch()} type="button">Thử lại</button>
        </p>
      )}
      {!isLoading && !error && (
        <ol className="related-topics__list">
          {items.map((topic) => (
            <li key={topic.id}>
              <Link className="related-topics__title" to={appRoutes.topic(topic.id)}>{topic.title}</Link>
              <p className="related-topics__stats">
                {formatCompactCount(topic.viewCount)} lượt xem
                <span aria-hidden="true"> · </span>
                {topic.scoreHidden ? 'điểm đang ẩn' : `${formatCompactCount(topic.score)} điểm`}
              </p>
            </li>
          ))}
        </ol>
      )}
    </section>
  )
}
