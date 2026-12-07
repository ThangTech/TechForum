import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import type { OwnTopic } from '../types/topics'
import { appRoutes } from '../../../app/appRoutes'
import { PageShell } from '../../../shared/components/PageShell'
import { Panel } from '../../../shared/components/Panel'
import { useTranslation } from 'react-i18next'

interface TopicCreatedPanelProps {
  actionLabel?: string
  topic: OwnTopic
  onReset: () => void
}

export const TopicCreatedPanel = ({ actionLabel, topic, onReset }: TopicCreatedPanelProps) => {
  const { t } = useTranslation('topics')
  return (
    <PageShell compact maxWidth={720}>
      <Panel component="section" role="status" sx={{ p: 4, textAlign: 'center' }} tone="success">
        <Typography sx={{ color: 'success.main', fontSize: '0.75rem', fontWeight: 700, letterSpacing: '0.1em', textTransform: 'uppercase' }}>{t('created.saved')}</Typography>
        <Typography component="h1" sx={{ mt: 1, color: 'var(--color-heading)', fontSize: '1.5rem', fontWeight: 800 }}>{topic.title}</Typography>
        <Typography color="text.secondary" sx={{ mt: 1.5 }} variant="body2">
          {topic.status === 'published'
            ? t('created.published')
            : topic.status === 'pending'
              ? t('created.pending')
              : t('created.draft')}
        </Typography>
        <Stack direction="row" sx={{ mt: 3, justifyContent: 'center', gap: 1.5 }}>
          {topic.status !== 'draft' && (
            <Button component={Link} to={appRoutes.topic(topic.id)} variant="contained">{t('created.view')}</Button>
          )}
          <Button onClick={onReset} type="button" variant="outlined">{actionLabel ?? t('created.writeAnother')}</Button>
        </Stack>
      </Panel>
    </PageShell>
  )
}
