import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import ToggleButton from '@mui/material/ToggleButton'
import ToggleButtonGroup from '@mui/material/ToggleButtonGroup'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { CreatorMetricCards } from '../components/CreatorMetricCards'
import { CreatorTopicTable } from '../components/CreatorTopicTable'
import { CreatorTrendChart } from '../components/CreatorTrendChart'
import { useCreatorCenterPage } from '../hooks/useCreatorCenterPage'
import type { CreatorRange } from '../types/creator'
import { creatorRanges, fullDate } from '../utils/creatorMetrics'
import '../styles/creator.css'
import { useTranslation } from 'react-i18next'

export const CreatorCenterPage = () => {
  const { t } = useTranslation('creator')
  const view = useCreatorCenterPage()
  const { overview, topics } = view

  return (
    <PageShell compact maxWidth={1240}>
      <PageHeading
        actions={(
          <div className="creator-toolbar">
            <ToggleButtonGroup
              aria-label={t('rangeLabel')}
              exclusive
              onChange={(_, value: CreatorRange | null) => value && view.changeDays(value)}
              size="small"
              value={view.days}
            >
              {creatorRanges.map((range) => <ToggleButton key={range} value={range}>{t('days', { count: range })}</ToggleButton>)}
            </ToggleButtonGroup>
            <Button component={Link} to={appRoutes.write} variant="contained">{t('write')}</Button>
          </div>
        )}
        description={t('description')}
        eyebrow={t('eyebrow')}
        size="medium"
        title={t('title')}
      />

      <Box sx={{ mt: 3, display: 'grid', gap: 2 }}>
        <AsyncStatePanel
          error={view.overviewError}
          isLoading={view.isOverviewLoading}
          loadingText={t('loading')}
          onRetry={view.retryOverview}
        />
        {!view.isOverviewLoading && !view.overviewError && overview && (
          <>
            <CreatorMetricCards cards={view.cards} onSelect={view.changeMetric} selected={view.metric.key} />
            <p className="creator-note">
              {t('note', { start: fullDate(overview.startDate), end: fullDate(overview.endDate), days: overview.days })}
            </p>
            <CreatorTrendChart days={overview.days} metric={view.metric} series={overview.series} />
          </>
        )}

        <AsyncStatePanel
          error={view.topicsError}
          isLoading={view.isTopicsLoading}
          loadingText={t('topicsLoading')}
          onRetry={view.retryTopics}
        />
        {!view.isTopicsLoading && !view.topicsError && topics && (
          <CreatorTopicTable
            data={topics}
            days={view.days}
            onPageChange={view.changePage}
            onSortChange={view.changeSort}
            sort={view.sort}
          />
        )}
      </Box>
    </PageShell>
  )
}
