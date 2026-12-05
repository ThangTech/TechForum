import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Tab from '@mui/material/Tab'
import Tabs from '@mui/material/Tabs'
import { Link } from 'react-router-dom'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { ConfirmDialog } from '../../../shared/feedback/ConfirmDialog'
import { OwnTopicFilters } from '../components/OwnTopicFilters'
import { OwnTopicList } from '../components/OwnTopicList'
import { appRoutes } from '../../../app/appRoutes'
import { useMyTopicsPage } from '../hooks/useMyTopicsPage'
import type { OwnTopicStatus } from '../types/topics'

type StatusTab = OwnTopicStatus | 'all'

const statusTabs: [StatusTab, string, string][] = [
  ['all', 'Tất cả', 'Bạn chưa có nội dung phù hợp với bộ lọc.'],
  ['published', 'Đã đăng', 'Bạn chưa đăng bài nào phù hợp với bộ lọc.'],
  ['pending', 'Chờ duyệt', 'Không có bài nào đang chờ duyệt ảnh hoặc video.'],
  ['draft', 'Bản nháp', 'Bạn chưa có bản nháp nào. Khi viết bài, bấm "Lưu nháp" để viết tiếp sau.'],
]

export const MyTopicsPage = () => {
  const view = useMyTopicsPage()
  const { data, filters, removal } = view
  const currentTab: StatusTab = filters.status ?? 'all'
  const emptyText = statusTabs.find(([value]) => value === currentTab)?.[2]

  return (
    <PageShell>
      <PageHeading
        actions={<Button component={Link} to={appRoutes.write} variant="contained">Viết nội dung</Button>}
        description="Quản lý bản nháp và theo dõi trạng thái nội dung đã xuất bản."
        eyebrow="Không gian cá nhân"
        title="Nội dung của tôi"
      />

      <Tabs
        aria-label="Trạng thái nội dung"
        onChange={(_, value: StatusTab) => view.changeStatus(value === 'all' ? undefined : value)}
        sx={{ mt: 2, borderBottom: 1, borderColor: 'divider' }}
        value={currentTab}
        variant="scrollable"
      >
        {statusTabs.map(([value, label]) => (
          <Tab
            key={value}
            label={label}
            sx={{ minWidth: { xs: 0, sm: 90 }, px: { xs: 1.5, sm: 2 }, color: 'text.secondary', '&.Mui-selected': { color: 'primary.main' } }}
            value={value}
          />
        ))}
      </Tabs>

      <Box sx={{ mt: 3 }}>
        <OwnTopicFilters
          key={`${filters.keyword}-${filters.type ?? 'all'}`}
          initialKeyword={filters.keyword}
          initialType={filters.type}
          onApply={view.applyFilters}
        />
      </Box>

      <Box sx={{ mt: 3 }}>
        <AsyncStatePanel
          error={view.error}
          isLoading={view.isLoading}
          loadingText="Đang tải nội dung của bạn…"
          onRetry={view.retry}
        />
        {!view.isLoading && !view.error && data && (
          <OwnTopicList
            data={data}
            emptyText={emptyText}
            onDelete={removal.ask}
            onPageChange={view.changePage}
          />
        )}
      </Box>
      <ConfirmDialog
        confirmLabel="Xóa nội dung"
        description="Bài sẽ bị gỡ khỏi trang. Bài đã có người trả lời thì không tự xóa được; hãy liên hệ quản trị viên."
        isBusy={removal.isBusy}
        isOpen={removal.isOpen}
        onCancel={removal.cancel}
        onConfirm={() => void removal.confirm()}
        title="Xóa nội dung này?"
      />
    </PageShell>
  )
}
