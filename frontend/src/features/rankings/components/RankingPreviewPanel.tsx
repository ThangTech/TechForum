import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { useTopicRanking } from '../hooks/rankings'
import { RankingCard } from './RankingCard'
import { TopicRankingList } from './RankingLists'
import '../styles/rankings.css'
import { useTranslation } from 'react-i18next'

// Khối nhỏ ở cột phải trang chủ: 5 bài nổi bật nhất tuần này, dẫn tới bảng đầy đủ.
export const RankingPreviewPanel = () => {
  const { t } = useTranslation('rankings')
  const query = useTopicRanking('week', undefined, 5)

  return (
    <RankingCard
      emptyText={t('preview.empty')}
      error={getErrorMessage(query.error)}
      footer={<Link className="ranking-card__more" to={appRoutes.rankings}>{t('preview.more')}</Link>}
      generatedAtUtc={null}
      isEmpty={query.data?.items.length === 0}
      isLoading={isInitialLoading(query)}
      isUpdating={false}
      onRetry={() => void query.refetch()}
      title={t('preview.title')}
      titleId="ranking-preview-title"
    >
      <TopicRankingList compact items={query.data?.items ?? []} />
    </RankingCard>
  )
}
