import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import type { TopicFeedMode, TopicPage, TopicType } from '../types/topics'
import { Panel } from '../../../shared/components/Panel'
import { PanelList } from '../../../shared/components/PanelList'
import { TopicSummaryItem } from './TopicSummaryItem'
import { showsScore } from '../../home/utils/feedLogic'
import { useTranslation } from 'react-i18next'

interface TopicFeedProps {
  data: TopicPage | null
  error: string | null
  isLoading: boolean
  onPageChange: (page: number) => void
  onRetry: () => void
  onFilter: (key: 'categoryId' | 'tagId', value: string) => void
  selectedType?: TopicType
  isDiscussion?: boolean
  feed?: TopicFeedMode
  requiresLogin?: boolean
  loginUrl?: string
  onShowLatest?: () => void
}

export const TopicFeed = ({
  data,
  error,
  isLoading,
  onPageChange,
  onRetry,
  onFilter,
  selectedType,
  isDiscussion,
  feed = 'latest',
  requiresLogin = false,
  loginUrl = '/login',
  onShowLatest,
}: TopicFeedProps) => {
  const { t } = useTranslation(['topics', 'common', 'home'])
  const emptyKey = feed === 'following' || feed === 'weekly' || feed === 'top' ? feed : 'other'
  return (
  <Stack aria-labelledby="topic-feed-title" component="section" data-tour="content-feed" spacing={1.5}>
    <Stack direction="row" sx={{ alignItems: 'baseline', justifyContent: 'space-between', gap: 2 }}>
      <Typography component="h2" id="topic-feed-title" sx={{ color: 'var(--color-heading)', fontSize: '1.25rem', fontWeight: 700 }}>
        {selectedType === 'article' ? t('home:filters.article') : selectedType === 'question' ? t('home:filters.question') : t('types.both')}
      </Typography>
      {isDiscussion && <Typography color="text.secondary" sx={{ fontSize: '0.8125rem' }}>{t('feed.discussing')}</Typography>}
    </Stack>

    {isLoading && (
      <Box className="surface-card" role="status" sx={{ p: 4, textAlign: 'center' }}>
        <Typography color="text.secondary" variant="body2">{t('feed.loading')}</Typography>
      </Box>
    )}
    {!isLoading && requiresLogin && (
      <Stack className="surface-card" spacing={1.5} sx={{ p: 3, alignItems: 'center', textAlign: 'center' }}>
        <Typography color="text.secondary" variant="body2">{t('feed.loginHint')}</Typography>
        <Button component={Link} to={loginUrl} variant="contained">{t('feed.signIn')}</Button>
      </Stack>
    )}
    {!isLoading && !requiresLogin && error && (
      <Stack className="surface-card" role="alert" spacing={2} sx={{ p: 4, alignItems: 'center', textAlign: 'center' }}>
        <Typography color="error" variant="body2">{error}</Typography>
        <Button onClick={onRetry} variant="outlined">{t('common:retry')}</Button>
      </Stack>
    )}
    {!isLoading && !requiresLogin && !error && data?.items.length === 0 && (
      <Stack className="surface-card" spacing={1.5} sx={{ p: 3, alignItems: 'center', textAlign: 'center' }}>
        <Typography color="text.secondary" variant="body2">{t(`feed.empty.${emptyKey}`)}</Typography>
        {feed !== 'latest' && (
          <MuiLink component="button" onClick={onShowLatest} sx={{ fontWeight: 600 }} type="button" underline="always">{t('feed.showLatest')}</MuiLink>
        )}
        {data.totalItems > 0 && (
          <MuiLink
            component="button"
            onClick={() => onPageChange(Math.max(1, data.totalPages))}
            sx={{ fontWeight: 600 }}
            type="button"
            underline="always"
          >{t('feed.lastPage')}</MuiLink>
        )}
      </Stack>
    )}
    {!isLoading && !requiresLogin && !error && data && data.items.length > 0 && (
      <>
        <Panel>
          <PanelList>
            {data.items.map((topic) => (
              <Box
                component="li"
                key={topic.id}
                sx={{
                  px: { xs: 2, sm: 2.5 },
                  py: 2,
                  bgcolor: topic.isPinned ? 'var(--color-pinned)' : undefined,
                  '&:hover': { bgcolor: topic.isPinned ? 'var(--color-pinned-hover)' : 'var(--color-subtle)' },
                }}
              >
                <TopicSummaryItem onFilter={onFilter} showScore={showsScore(feed)} topic={topic} isDiscussion={isDiscussion} />
              </Box>
            ))}
          </PanelList>
        </Panel>
        <Stack
          aria-label={t('feed.pagination')}
          className="surface-card"
          component="nav"
          direction="row"
          sx={{ p: 2, flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', gap: 1.5, color: 'text.secondary', fontSize: '0.875rem' }}
        >
          <span>{t('feed.position', { page: data.page, totalPages: Math.max(data.totalPages, 1), count: data.totalItems })}</span>
          <Stack direction="row" spacing={1}>
            <Button disabled={data.page <= 1} onClick={() => onPageChange(data.page - 1)} variant="outlined">{t('common:pager.previous')}</Button>
            <Button disabled={data.page >= data.totalPages} onClick={() => onPageChange(data.page + 1)} variant="outlined">{t('common:pager.next')}</Button>
          </Stack>
        </Stack>
      </>
    )}
  </Stack>
)
}
