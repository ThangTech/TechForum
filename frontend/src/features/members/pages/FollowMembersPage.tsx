import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { appRoutes } from '../../../app/appRoutes'
import { PageBreadcrumbs } from '../../../shared/components/PageBreadcrumbs'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { Pager } from '../../../shared/components/Pager'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { FollowMemberList } from '../components/FollowMemberList'
import { useFollowMembersPage } from '../hooks/useFollowMembersPage'
import { useTranslation } from 'react-i18next'

interface FollowMembersPageProps {
  kind: 'followers' | 'following'
}

export const FollowMembersPage = ({ kind }: FollowMembersPageProps) => {
  const { t } = useTranslation(['members', 'topics'])
  const { userId, title, memberName, data, isLoading, error, notFoundTitle, retry, changePage } = useFollowMembersPage(kind)

  return (
    <PageShell compact maxWidth={760}>
      <PageBreadcrumbs
        items={[
          { label: t('topics:detail.home'), to: appRoutes.home },
          { label: memberName, to: appRoutes.member(userId) },
          { label: title },
        ]}
      />
      <Box sx={{ mt: 3 }}>
        <PageHeading eyebrow={t('follow.eyebrow')} title={title} />
      </Box>
      <Box sx={{ mt: 3 }}>
        <AsyncStatePanel error={error} isLoading={isLoading} loadingText={t('follow.loading')} notFoundTitle={notFoundTitle} onRetry={retry} />
      </Box>
      {!isLoading && !error && data && (
        <Stack spacing={2.5} sx={{ mt: 3 }}>
          <Typography color="text.secondary" variant="body2">{t('follow.count', { count: data.totalItems })}</Typography>
          <FollowMemberList members={data.items} />
          <Pager label={t('follow.pagination')} onChange={changePage} page={data.page} totalPages={data.totalPages} />
        </Stack>
      )}
    </PageShell>
  )
}
