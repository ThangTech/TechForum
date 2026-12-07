import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import MenuItem from '@mui/material/MenuItem'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import type { ReportStatus } from '../types/reports'
import { StatusBadge, type BadgeTone } from '../../admin/components/StatusBadge'
import { EmptyPanel } from '../../../shared/components/EmptyPanel'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { Pager } from '../../../shared/components/Pager'
import { Panel } from '../../../shared/components/Panel'
import { PanelList } from '../../../shared/components/PanelList'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { useMyReportsPage } from '../hooks/useMyReportsPage'
import { useTranslation } from 'react-i18next'
import { formatDate as formatLocalDate } from '../../../shared/i18n/format'

const statusTones: Record<ReportStatus, BadgeTone> = {
  pending: 'amber',
  accepted: 'green',
  rejected: 'neutral',
}
const formatDate = (value: string) => formatLocalDate(value, { dateStyle: 'medium', timeStyle: 'short' })

// Long texts typed by members keep their line breaks and wrap instead of overflowing.
const longTextSx = { lineHeight: '1.5rem', whiteSpace: 'pre-wrap', overflowWrap: 'break-word' } as const

export const MyReportsPage = () => {
  const { t } = useTranslation('reports')
  const view = useMyReportsPage()
  const { data, page, status } = view

  return (
    <PageShell compact maxWidth={1240}>
      <PageHeading
        description={t('mine.description')}
        eyebrow={t('mine.eyebrow')}
        size="medium"
        title={t('mine.title')}
      />
      <Stack direction="row" sx={{ my: 3, flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 2 }}>
        <TextField
          fullWidth={false}
          label={t('mine.status')}
          onChange={(event) => view.changeStatus(event.target.value)}
          select
          size="small"
          slotProps={{ select: { displayEmpty: true }, inputLabel: { shrink: true } }}
          sx={{ minWidth: 200 }}
          value={status}
        >
          <MenuItem value="">{t('mine.all')}</MenuItem>
          <MenuItem value="pending">{t('mine.statuses.pending')}</MenuItem>
          <MenuItem value="accepted">{t('mine.statuses.accepted')}</MenuItem>
          <MenuItem value="rejected">{t('mine.statuses.rejected')}</MenuItem>
        </TextField>
        <MuiLink component={Link} sx={{ fontSize: '0.875rem', fontWeight: 600 }} to="/notifications" underline="hover">
          {t('mine.notifications')}
        </MuiLink>
      </Stack>
      <AsyncStatePanel
        error={view.error}
        isLoading={view.isLoading}
        loadingText={t('mine.loading')}
        onRetry={view.retry}
      />
      {!view.isLoading && !view.error && data && (
        <>
          <Typography color="text.secondary" sx={{ mb: 1.5 }} variant="body2">{t('mine.count', { count: data.totalItems })}</Typography>
          {data.items.length === 0 ? (
            <EmptyPanel>{t('mine.empty')}</EmptyPanel>
          ) : (
            <Panel>
              <PanelList>
                {data.items.map((item) => (
                  <Box component="li" key={item.id} sx={{ p: { xs: 2.5, sm: 3 } }}>
                    <Stack direction="row" sx={{ flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 1.5 }}>
                      <Typography component="h2" sx={{ color: 'text.primary', fontWeight: 700 }}>
                        {item.targetType === 'topic' ? t('mine.topicTarget') : t('mine.answerTarget')}
                      </Typography>
                      <StatusBadge tone={statusTones[item.status]}>{t(`mine.statuses.${item.status}`)}</StatusBadge>
                    </Stack>
                    {item.topicId && item.targetTitle ? (
                      <MuiLink
                        component={Link}
                        sx={{ display: 'inline-block', mt: 1.5, fontSize: '0.875rem', fontWeight: 600 }}
                        to={`/topics/${item.topicId}${item.targetType === 'answer' ? `#answer-${item.targetId}` : ''}`}
                        underline="hover"
                      >
                        {item.targetTitle}
                      </MuiLink>
                    ) : (
                      <Typography color="text.secondary" sx={{ mt: 1.5 }} variant="body2">{t('mine.gone')}</Typography>
                    )}
                    <Typography sx={{ mt: 1.5, color: 'text.primary' }} variant="body2">
                      <strong>{t('mine.reason')}</strong> {t(`reasons.${item.reason}`)}
                    </Typography>
                    {item.details && (
                      <Typography color="text.secondary" sx={{ ...longTextSx, mt: 0.5 }} variant="body2">{item.details}</Typography>
                    )}
                    <Typography color="text.secondary" sx={{ mt: 1.5, fontSize: '0.75rem' }}>{t('mine.sentAt', { time: formatDate(item.createdAtUtc) })}</Typography>
                    {item.resolutionNote && (
                      <Box sx={{ mt: 2, p: 2, borderLeft: 2, borderColor: 'primary.main', bgcolor: 'var(--color-subtle)' }}>
                        <Typography component="h3" sx={{ color: 'text.primary', fontSize: '0.875rem', fontWeight: 700 }}>{t('mine.result')}</Typography>
                        <Typography sx={{ ...longTextSx, mt: 0.5, color: 'text.primary' }} variant="body2">{item.resolutionNote}</Typography>
                        {item.resolvedAtUtc && (
                          <Typography color="text.secondary" sx={{ mt: 1, fontSize: '0.75rem' }}>{t('mine.resolvedAt', { time: formatDate(item.resolvedAtUtc) })}</Typography>
                        )}
                      </Box>
                    )}
                  </Box>
                ))}
              </PanelList>
            </Panel>
          )}
          {page > Math.max(1, data.totalPages) && (
            <Box sx={{ mt: 2.5 }}>
              <Button onClick={() => view.changePage(Math.max(1, data.totalPages))} variant="outlined">{t('mine.lastPage')}</Button>
            </Box>
          )}
          {page <= data.totalPages && (
            <Pager label={t('mine.pagination')} onChange={view.changePage} page={page} totalPages={data.totalPages} />
          )}
        </>
      )}
    </PageShell>
  )
}
