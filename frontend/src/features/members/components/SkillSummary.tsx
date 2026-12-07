import MuiLink from '@mui/material/Link'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import type { SkillCommunity } from '../types/skills'
import { appRoutes } from '../../../app/appRoutes'
import { Panel } from '../../../shared/components/Panel'
import { InlineStats } from '../../../shared/components/InlineStats'
import { useTranslation } from 'react-i18next'

interface SkillSummaryProps {
  community: SkillCommunity
}

export const SkillSummary = ({ community }: SkillSummaryProps) => {
  const { t } = useTranslation('members')
  return (
    <Panel component="section" sx={{ p: { xs: 3, sm: 4 } }}>
      <p className="eyebrow">{t('skill.eyebrow')}</p>
      <Typography component="h1" sx={{ color: 'var(--color-heading)', fontSize: '1.875rem', fontWeight: 800 }}>#{community.tag.name}</Typography>
      {community.tag.description && <Typography color="text.secondary" sx={{ mt: 1.5 }}>{community.tag.description}</Typography>}
      <InlineStats
        items={[
          { value: community.topicCount, label: t('skill.publicTopics') },
          { value: community.memberCount, label: t('skill.activeMembers') },
        ]}
        label={t('skill.statsLabel')}
        sx={{ mt: 2 }}
      />
      <MuiLink
        component={Link}
        sx={{ display: 'inline-block', mt: 2.5, fontSize: '0.875rem', fontWeight: 700 }}
        to={`${appRoutes.home}?tagId=${community.tag.id}`}
        underline="hover"
      >
        {t('skill.viewTopics')}
      </MuiLink>
    </Panel>
  )
}
