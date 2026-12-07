import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Chip from '@mui/material/Chip'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import type { OwnTopicPage } from '../types/topics'
import { appRoutes } from '../../../app/appRoutes'
import { Panel } from '../../../shared/components/Panel'
import { PanelList } from '../../../shared/components/PanelList'
import { TopicTypeBadge } from './TopicTypeBadge'
import { useTranslation } from 'react-i18next'
import { formatDate as formatLocalDate } from '../../../shared/i18n/format'

interface OwnTopicListProps {
  data: OwnTopicPage
  emptyText?: string
  onDelete: (id: string) => void
  onPageChange: (page: number) => void
}

const formatDate = (value: string) => formatLocalDate(value, { dateStyle: 'medium' })

const titleSx = { display: 'block', mt: 1.5, color: 'var(--color-heading)', fontSize: '1.125rem', fontWeight: 700 } as const

export const OwnTopicList = ({ data, emptyText, onDelete, onPageChange }: OwnTopicListProps) => {
  const { t } = useTranslation(['topics', 'common'])
  if (data.items.length === 0) {
    return (
      <Panel sx={{ p: 5, textAlign: 'center' }}>
        <Typography color="text.secondary" variant="body2">{emptyText ?? t('own.empty')}</Typography>
        <Button component={Link} sx={{ mt: 2 }} to={appRoutes.write} variant="contained">{t('own.writeFirst')}</Button>
      </Panel>
    )
  }

  return (
    <Panel aria-label={t('own.listLabel')} component="section">
      <PanelList>
        {data.items.map((topic) => (
          <Box component="li" key={topic.id} sx={{ p: { xs: 2.5, sm: 3 } }}>
            <Stack direction="row" sx={{ flexWrap: 'wrap', alignItems: 'center', gap: 1 }}>
              <TopicTypeBadge type={topic.type} />
              <Chip
                label={t(`own.status.${topic.status}`)}
                size="small"
                sx={topic.status === 'published'
                  ? { bgcolor: 'success.light', color: 'success.main', fontWeight: 700 }
                  : topic.status === 'pending'
                    ? { bgcolor: 'var(--color-question-soft)', color: 'var(--color-question)', fontWeight: 700 }
                    : { bgcolor: 'var(--color-hover)', color: 'text.primary', fontWeight: 700 }}
              />
              {topic.isHiddenByModerator && <Typography color="error" component="span" sx={{ fontSize: '0.75rem', fontWeight: 700 }}>{t('own.hiddenByModerator')}</Typography>}
              {topic.isDiscussionLocked && <Typography color="text.secondary" component="span" sx={{ fontSize: '0.75rem', fontWeight: 600 }}>{t('summary.locked')}</Typography>}
            </Stack>
            {topic.status !== 'draft' && !topic.isHiddenByModerator ? (
              <MuiLink component={Link} sx={{ ...titleSx, '&:hover': { color: 'primary.main' } }} to={appRoutes.topic(topic.id)} underline="none">
                {topic.title}
              </MuiLink>
            ) : (
              <Typography component="h2" sx={titleSx}>{topic.title}</Typography>
            )}
            <Typography color="text.secondary" sx={{ mt: 1, lineHeight: '1.5rem' }} variant="body2">{topic.summary}</Typography>
            <Stack direction="row" sx={{ mt: 2, flexWrap: 'wrap', columnGap: 1.5, rowGap: 1, color: 'text.secondary', fontSize: '0.75rem' }}>
              <span>{topic.category.name}</span>
              <span aria-hidden="true">·</span>
              <span>{t('own.created', { date: formatDate(topic.createdAtUtc) })}</span>
              {topic.updatedAtUtc && <span>{t('own.updated', { date: formatDate(topic.updatedAtUtc) })}</span>}
            </Stack>
            {topic.tags.length > 0 && (
              <Stack direction="row" sx={{ mt: 1.5, flexWrap: 'wrap', gap: 1 }}>
                {topic.tags.map((tag) => (
                  <Chip key={tag.id} label={`#${tag.name}`} size="small" sx={{ bgcolor: 'var(--color-hover)', color: 'text.secondary', fontWeight: 600 }} />
                ))}
              </Stack>
            )}
            <Stack direction="row" sx={{ mt: 2, flexWrap: 'wrap', gap: 1 }}>
              <Button component={Link} to={appRoutes.editTopic(topic.id)} variant="outlined">{t('own.edit')}</Button>
              <Button onClick={() => onDelete(topic.id)} variant="text">{t('own.delete')}</Button>
            </Stack>
          </Box>
        ))}
      </PanelList>
      <Stack direction="row" sx={{ p: 2, alignItems: 'center', justifyContent: 'space-between', borderTop: 1, borderColor: 'divider', color: 'text.secondary', fontSize: '0.875rem' }}>
        <span>{t('feed.position', { page: data.page, totalPages: Math.max(data.totalPages, 1), count: data.totalItems })}</span>
        <Stack direction="row" spacing={1}>
          <Button disabled={data.page <= 1} onClick={() => onPageChange(data.page - 1)} variant="outlined">{t('common:pager.previous')}</Button>
          <Button disabled={data.page >= data.totalPages} onClick={() => onPageChange(data.page + 1)} variant="outlined">{t('common:pager.next')}</Button>
        </Stack>
      </Stack>
    </Panel>
  )
}
