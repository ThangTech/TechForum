import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { HeatIcon } from '../../../shared/components/StatIcons'
import { formatCompactCount } from '../../../shared/utils/formatCounts'
import { UserAvatar } from '../../members/components/UserAvatar'
import type { RankedAuthor, RankedTopic } from '../types/rankings'

// Ba hạng đầu có màu riêng giống bục trao giải.
const RankNumber = ({ rank }: { rank: number }) => (
  <span className={`ranking-row__rank${rank <= 3 ? ` ranking-row__rank--top${rank}` : ''}`}>
    <span className="sr-only">Hạng </span>{rank}
  </span>
)

const Heat = ({ value }: { value: number }) => (
  <span className="ranking-row__heat" title="Độ hot trong khoảng thời gian đã chọn">
    <HeatIcon />{formatCompactCount(value)}<span className="sr-only"> điểm độ hot</span>
  </span>
)

interface TopicRankingListProps {
  items: RankedTopic[]
  // Bản gọn ở cột phải trang chủ: chỉ hạng, tiêu đề và độ hot.
  compact?: boolean
}

export const TopicRankingList = ({ items, compact = false }: TopicRankingListProps) => (
  <ol className={`ranking-list${compact ? ' ranking-list--compact' : ''}`}>
    {items.map((item) => (
      <li className="ranking-row" key={item.id}>
        <RankNumber rank={item.rank} />
        <div className="ranking-row__body">
          <Link className="ranking-row__title" to={appRoutes.topic(item.id)}>{item.title}</Link>
          {!compact && (
            <p className="ranking-row__meta">
              <span>{item.type === 'Question' ? 'Câu hỏi' : 'Bài viết'}</span>
              <span>{item.category.name}</span>
              <Link to={appRoutes.member(item.author.id)}>{item.author.displayName}</Link>
              <span>{formatCompactCount(item.viewCount)} lượt đọc</span>
              {item.answerCount > 0 && <span>{formatCompactCount(item.answerCount)} trả lời</span>}
            </p>
          )}
        </div>
        <Heat value={item.heat} />
      </li>
    ))}
  </ol>
)

export const AuthorRankingList = ({ items }: { items: RankedAuthor[] }) => (
  <ol className="ranking-list">
    {items.map((item) => (
      <li className="ranking-row" key={item.id}>
        <RankNumber rank={item.rank} />
        <UserAvatar avatarUrl={item.avatarUrl} displayName={item.displayName} />
        <div className="ranking-row__body">
          <Link className="ranking-row__title" to={appRoutes.member(item.id)}>{item.displayName}</Link>
          <p className="ranking-row__meta">
            <span>{formatCompactCount(item.reputation)} danh tiếng</span>
            <span>{formatCompactCount(item.followerCount)} người theo dõi</span>
          </p>
        </div>
        <Heat value={item.heat} />
      </li>
    ))}
  </ol>
)
