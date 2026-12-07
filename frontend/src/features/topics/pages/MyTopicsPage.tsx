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
import { useTranslation } from 'react-i18next'

type StatusTab = OwnTopicStatus | 'all'

// Tên tab và câu khi trống nằm trong từ điển topics (myTopics.tabs, myTopics.empty).
const statusTabs: StatusTab[] = ['all', 'published', 'pending', 'draft']

export const MyTopicsPage = () => {
  const { t } = useTranslation('topics')
  const view = useMyTopicsPage()
  const { data, filters, removal } = view
  const currentTab: StatusTab = filters.status ?? 'all'
  const emptyText = t(`myTopics.empty.${currentTab}`)

  return (
    <PageShell>
      <PageHeading
        actions={<Button component={Link} to={appRoutes.write} variant="contained">{t('myTopics.write')}</Button>}
        description={t('myTopics.description')}
        eyebrow={t('myTopics.eyebrow')}
        title={t('myTopics.title')}
      />

      <Tabs
        aria-label={t('myTopics.statusLabel')}
        onChange={(_, value: StatusTab) => view.changeStatus(value === 'all' ? undefined : value)}
        sx={{ mt: 2, borderBottom: 1, borderColor: 'divider' }}
        value={currentTab}
        variant="scrollable"
      >
        {statusTabs.map((value) => (
          <Tab
            key={value}
            label={t(`myTopics.tabs.${value}`)}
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
          loadingText={t('myTopics.loading')}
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
        confirmLabel={t('myTopics.deleteConfirm')}
        description={t('myTopics.deleteDescription')}
        isBusy={removal.isBusy}
        isOpen={removal.isOpen}
        onCancel={removal.cancel}
        onConfirm={() => void removal.confirm()}
        title={t('myTopics.deleteTitle')}
      />
    </PageShell>
  )
}
