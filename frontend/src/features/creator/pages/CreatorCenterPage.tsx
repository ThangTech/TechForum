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

export const CreatorCenterPage = () => {
  const view = useCreatorCenterPage()
  const { overview, topics } = view

  return (
    <PageShell compact maxWidth={1240}>
      <PageHeading
        actions={(
          <div className="creator-toolbar">
            <ToggleButtonGroup
              aria-label="Khoảng thời gian"
              exclusive
              onChange={(_, value: CreatorRange | null) => value && view.changeDays(value)}
              size="small"
              value={view.days}
            >
              {creatorRanges.map((range) => <ToggleButton key={range} value={range}>{range} ngày</ToggleButton>)}
            </ToggleButtonGroup>
            <Button component={Link} to={appRoutes.write} variant="contained">Viết nội dung</Button>
          </div>
        )}
        description="Theo dõi lượt đọc, bình chọn, lượt lưu và người theo dõi từ nội dung bạn đã đăng."
        eyebrow="Tài khoản cá nhân"
        size="medium"
        title="Trung tâm sáng tác"
      />

      <Box sx={{ mt: 3, display: 'grid', gap: 2 }}>
        <AsyncStatePanel
          error={view.overviewError}
          isLoading={view.isOverviewLoading}
          loadingText="Đang tải số liệu…"
          onRetry={view.retryOverview}
        />
        {!view.isOverviewLoading && !view.overviewError && overview && (
          <>
            <CreatorMetricCards cards={view.cards} onSelect={view.changeMetric} selected={view.metric.key} />
            <p className="creator-note">
              Số trong kỳ tính từ {fullDate(overview.startDate)} đến {fullDate(overview.endDate)} (giờ Việt Nam) và so
              với {overview.days} ngày liền trước; "Tổng" là số tới nay. Chỉ tính nội dung đang công khai, không tính
              lượt bạn tự lưu hay tự trả lời bài của mình.
            </p>
            <CreatorTrendChart days={overview.days} metric={view.metric} series={overview.series} />
          </>
        )}

        <AsyncStatePanel
          error={view.topicsError}
          isLoading={view.isTopicsLoading}
          loadingText="Đang tải số liệu từng bài…"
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
