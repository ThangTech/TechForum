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

// Bảng xếp hạng: bài viết nổi bật (lọc theo chuyên mục) bên trái, tác giả nổi bật và cách tính điểm bên phải.
export const RankingsPage = () => {
  const view = useRankingsPage()
  const { topics, authors } = view

  const periodButtons = (
    <div aria-label="Khoảng thời gian" className="ranking-pills" role="group">
      {rankingPeriods.map(([value, label]) => (
        <button aria-pressed={view.period === value} className="ranking-pill" key={value} onClick={() => view.changePeriod(value)} type="button">
          {label}
        </button>
      ))}
    </div>
  )

  const categoryButtons = view.categories.length > 0 && (
    <div aria-label="Chuyên mục" className="ranking-pills ranking-pills--scroll" role="group">
      <button aria-pressed={!view.categoryId} className="ranking-pill" onClick={() => view.changeCategory(undefined)} type="button">Tổng hợp</button>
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
      <PageBreadcrumbs items={[{ label: 'Trang chủ', to: appRoutes.home }, { label: 'Bảng xếp hạng' }]} />
      <Box sx={{ mt: 3 }}>
        <PageHeading
          actions={periodButtons}
          description="Những bài được đọc, bình chọn, lưu và thảo luận nhiều nhất, cùng các tác giả có sức ảnh hưởng."
          eyebrow="Bảng xếp hạng"
          title="Nổi bật trong cộng đồng"
        />
      </Box>

      <div className="rankings-layout">
        <RankingCard
          emptyText="Chưa có bài nào có hoạt động trong khoảng thời gian này."
          error={topics.error}
          filters={categoryButtons}
          generatedAtUtc={topics.ranking?.generatedAtUtc ?? null}
          isEmpty={topics.ranking?.items.length === 0}
          isLoading={topics.isLoading}
          isUpdating={topics.isUpdating}
          onRetry={topics.retry}
          title="Bài viết nổi bật"
          titleId="topic-ranking-title"
        >
          <TopicRankingList items={topics.ranking?.items ?? []} />
        </RankingCard>

        <div className="rankings-side">
          <RankingCard
            emptyText="Chưa có tác giả nào có hoạt động trong khoảng thời gian này."
            error={authors.error}
            generatedAtUtc={null}
            isEmpty={authors.ranking?.items.length === 0}
            isLoading={authors.isLoading}
            isUpdating={authors.isUpdating}
            onRetry={authors.retry}
            title="Tác giả nổi bật"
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
