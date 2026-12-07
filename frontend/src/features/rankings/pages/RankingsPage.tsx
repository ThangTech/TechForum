import Box from '@mui/material/Box'
import { appRoutes } from '../../../app/appRoutes'
import { PageBreadcrumbs } from '../../../shared/components/PageBreadcrumbs'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { RankingCard } from '../components/RankingCard'
import { AuthorRankingList, TopicRankingList } from '../components/RankingLists'
import { RankingRules } from '../components/RankingRules'
import { useRankingsPage } from '../hooks/useRankingsPage'
import { rankingPeriods } from '../utils/rankingLogic'
import '../styles/rankings.css'
import { useTranslation } from 'react-i18next'

// Bảng xếp hạng: bài viết nổi bật (lọc theo chuyên mục) bên trái, tác giả nổi bật và cách tính điểm bên phải.
export const RankingsPage = () => {
  const { t } = useTranslation(['rankings', 'home', 'topics'])
  const view = useRankingsPage()
  const { topics, authors } = view

  const periodButtons = (
    <div aria-label={t('page.periodLabel')} className="ranking-pills" role="group">
      {rankingPeriods.map((value) => (
        <button aria-pressed={view.period === value} className="ranking-pill" key={value} onClick={() => view.changePeriod(value)} type="button">
          {t(`home:ranges.${value}`)}
        </button>
      ))}
    </div>
  )

  const categoryButtons = view.categories.length > 0 && (
    <div aria-label={t('page.categoryLabel')} className="ranking-pills ranking-pills--scroll" role="group">
      <button aria-pressed={!view.categoryId} className="ranking-pill" onClick={() => view.changeCategory(undefined)} type="button">{t('page.allCategories')}</button>
      {view.categories.map((category) => (
        <button
          aria-pressed={view.categoryId === category.id}
          className="ranking-pill"
          key={category.id}
          onClick={() => view.changeCategory(category.id)}
          type="button"
        >
          {category.name}
        </button>
      ))}
    </div>
  )

  return (
    <PageShell maxWidth={1120}>
      <PageBreadcrumbs items={[{ label: t('topics:detail.home'), to: appRoutes.home }, { label: t('page.breadcrumb') }]} />
      <Box sx={{ mt: 3 }}>
        <PageHeading
          actions={periodButtons}
          description={t('page.description')}
          eyebrow={t('page.eyebrow')}
          title={t('page.title')}
        />
      </Box>

      <div className="rankings-layout">
        <RankingCard
          emptyText={t('page.topicsEmpty')}
          error={topics.error}
          filters={categoryButtons}
          generatedAtUtc={topics.ranking?.generatedAtUtc ?? null}
          isEmpty={topics.ranking?.items.length === 0}
          isLoading={topics.isLoading}
          isUpdating={topics.isUpdating}
          onRetry={topics.retry}
          title={t('page.topicsTitle')}
          titleId="topic-ranking-title"
        >
          <TopicRankingList items={topics.ranking?.items ?? []} />
        </RankingCard>

        <div className="rankings-side">
          <RankingCard
            emptyText={t('page.authorsEmpty')}
            error={authors.error}
            generatedAtUtc={null}
            isEmpty={authors.ranking?.items.length === 0}
            isLoading={authors.isLoading}
            isUpdating={authors.isUpdating}
            onRetry={authors.retry}
            title={t('page.authorsTitle')}
            titleId="author-ranking-title"
          >
            <AuthorRankingList items={authors.ranking?.items ?? []} />
          </RankingCard>
          <RankingRules />
        </div>
      </div>
    </PageShell>
  )
}
