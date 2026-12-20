import { AnimatePresence } from 'motion/react'
import * as m from 'motion/react-m'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { HeatIcon } from '../../../shared/components/StatIcons'
import { formatCompactCount } from '../../../shared/utils/formatCounts'
import { UserAvatar } from '../../members/components/UserAvatar'
import type { RankedAuthor, RankedTopic } from '../types/rankings'
import { useTranslation } from 'react-i18next'

// Đổi khoảng thời gian hoặc chuyên mục: hàng còn trong bảng chạy tới thứ hạng mới, hàng mới hiện dần.
const rowMotion = {
  animate: { opacity: 1 },
  className: 'ranking-row',
  initial: { opacity: 0 },
  layout: 'position',
  transition: { duration: 0.35 },
} as const

// Ba hạng đầu có màu riêng giống bục trao giải.
const RankNumber = ({ rank }: { rank: number }) => {
  const { t } = useTranslation('rankings')
  return (
    <span className={`ranking-row__rank${rank <= 3 ? ` ranking-row__rank--top${rank}` : ''}`}>
      <span className="sr-only">{t('list.rank')}</span>{rank}
    </span>
  )
}

const Heat = ({ value }: { value: number }) => {
  const { t } = useTranslation('rankings')
  return (
    <span className="ranking-row__heat" title={t('list.heatTitle')}>
      <HeatIcon />{formatCompactCount(value)}<span className="sr-only"> {t('list.heatUnit')}</span>
    </span>
  )
}

interface TopicRankingListProps {
  items: RankedTopic[]
  // Bản gọn ở cột phải trang chủ: chỉ hạng, tiêu đề và độ hot.
  compact?: boolean
}

export const TopicRankingList = ({ items, compact = false }: TopicRankingListProps) => {
  const { t } = useTranslation(['rankings', 'topics'])
  return (
    <ol className={`ranking-list${compact ? ' ranking-list--compact' : ''}`}>
      <AnimatePresence initial={false}>
        {items.map((item) => (
          <m.li key={item.id} {...rowMotion}>
            <RankNumber rank={item.rank} />
            <div className="ranking-row__body">
              <Link className="ranking-row__title" to={appRoutes.topic(item.id)}>{item.title}</Link>
              {!compact && (
                <p className="ranking-row__meta">
                  <span>{item.type === 'Question' ? t('topics:types.question') : t('topics:types.article')}</span>
                  <span>{item.category.name}</span>
                  <Link to={appRoutes.member(item.author.id)}>{item.author.displayName}</Link>
                  <span>{t('list.views', { count: item.viewCount, value: formatCompactCount(item.viewCount) })}</span>
                  {item.answerCount > 0 && <span>{t('list.answers', { count: item.answerCount, value: formatCompactCount(item.answerCount) })}</span>}
                </p>
              )}
            </div>
            <Heat value={item.heat} />
          </m.li>
        ))}
      </AnimatePresence>
    </ol>
  )
}

export const AuthorRankingList = ({ items }: { items: RankedAuthor[] }) => {
  const { t } = useTranslation('rankings')
  return (
    <ol className="ranking-list">
      <AnimatePresence initial={false}>
        {items.map((item) => (
          <m.li key={item.id} {...rowMotion}>
            <RankNumber rank={item.rank} />
            <UserAvatar avatarUrl={item.avatarUrl} displayName={item.displayName} />
            <div className="ranking-row__body">
              <Link className="ranking-row__title" to={appRoutes.member(item.id)}>{item.displayName}</Link>
              <p className="ranking-row__meta">
                <span>{t('list.reputation', { value: formatCompactCount(item.reputation) })}</span>
                <span>{t('list.followers', { count: item.followerCount, value: formatCompactCount(item.followerCount) })}</span>
              </p>
            </div>
            <Heat value={item.heat} />
          </m.li>
        ))}
      </AnimatePresence>
    </ol>
  )
}
