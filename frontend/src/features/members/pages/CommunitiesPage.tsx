import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { useCommunitiesPage } from '../hooks/useCommunitiesPage'
import { useTranslation } from 'react-i18next'

export const CommunitiesPage = () => {
  const { t } = useTranslation('members')
  const { communities, isLoading, error, retry } = useCommunitiesPage()

  return (
    <main className="main-area" id="main-content">
      <div className="page-content">
        <section className="home-hero" aria-labelledby="page-title">
          <div className="home-hero__copy">
            <p className="eyebrow">{t('communities.eyebrow')}</p>
            <h1 id="page-title">{t('communities.title')}</h1>
            <p className="home-hero__description">
              {t('communities.lead')}
            </p>
          </div>
        </section>

        <AsyncStatePanel
          error={error}
          isLoading={isLoading}
          loadingText={t('communities.loading')}
          onRetry={retry}
        />

        {!isLoading && !error && communities.length === 0 && (
          <Box className="surface-card" sx={{ p: 4, textAlign: 'center' }}>
            <Typography color="text.secondary" variant="body2">{t('communities.empty')}</Typography>
          </Box>
        )}

        {!isLoading && !error && communities.length > 0 && (
          <ul className="community-grid">
            {communities.map(({ tag, topicCount, memberCount }) => (
              <li key={tag.id}>
                <Link className="community-card surface-card" to={appRoutes.skill(tag.id)}>
                  <span className="community-card__tag">#{tag.name}</span>
                  <span className="community-card__stats">
                    {topicCount > 0
                      ? `${t('communities.posts', { count: topicCount })} · ${t('communities.members', { count: memberCount })}`
                      : t('communities.noPosts')}
                  </span>
                  {tag.description && <span className="community-card__description">{tag.description}</span>}
                  <span className="community-card__action">{t('communities.view')}</span>
                </Link>
              </li>
            ))}
          </ul>
        )}
      </div>
    </main>
  )
}
