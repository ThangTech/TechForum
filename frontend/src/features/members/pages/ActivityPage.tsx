import Box from '@mui/material/Box'
import { ActivityList } from '../components/ActivityList'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { useActivityPage } from '../hooks/useActivityPage'
import { useTranslation } from 'react-i18next'

export const ActivityPage = () => {
  const { t } = useTranslation('members')
  const { data, isLoading, error, reload, changePage } = useActivityPage()

  return (
    <PageShell compact maxWidth={1240}>
      <Box sx={{ mb: 3 }}>
        <PageHeading
          description={t('activity.description')}
          eyebrow={t('activity.eyebrow')}
          size="medium"
          title={t('activity.title')}
        />
      </Box>
      <AsyncStatePanel error={error} isLoading={isLoading} loadingText={t('activity.loading')} onRetry={reload} />
      {!isLoading && !error && data && <ActivityList data={data} onPageChange={changePage} />}
    </PageShell>
  )
}
