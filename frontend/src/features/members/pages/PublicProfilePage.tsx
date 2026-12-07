import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { UserAvatar } from '../components/UserAvatar'
import { ProfileContent } from '../components/ProfileContent'
import { ProfileSidebar } from '../components/ProfileSidebar'
import { PageBreadcrumbs } from '../../../shared/components/PageBreadcrumbs'
import { PageShell } from '../../../shared/components/PageShell'
import { Panel } from '../../../shared/components/Panel'
import { appRoutes } from '../../../app/appRoutes'
import { usePublicProfilePage } from '../hooks/usePublicProfilePage'
import '../styles/profile.css'
import { useTranslation } from 'react-i18next'

// Trang cá nhân: phần đầu (avatar, tên, giới thiệu, nút), cột phải (thành tích, theo dõi, danh hiệu, kỹ năng) và các tab
// Bài viết / Câu hỏi / Câu trả lời bên dưới phần đầu.
export const PublicProfilePage = () => {
  const { t } = useTranslation(['members', 'topics'])
  const view = usePublicProfilePage()
  const { follow, isOwnProfile, profile } = view

  return (
    <PageShell>
      <PageBreadcrumbs items={[{ label: t('topics:detail.home'), to: appRoutes.home }, { label: profile?.displayName ?? t('profile.fallback') }]} />

      <Box sx={{ mt: 3 }}>
        <AsyncStatePanel
          error={view.error}
          isLoading={view.isLoading}
          notFoundTitle={view.notFoundTitle}
          loadingText={t('profile.loading')}
          onRetry={view.retry}
        />
      </Box>

      {!view.isLoading && !view.error && profile && (
        <div className="profile-layout">
          <Panel aria-labelledby="profile-title" className="profile-layout__header" component="section" sx={{ p: { xs: 3, sm: 4 } }}>
            <Stack direction="row" sx={{ flexWrap: 'wrap', alignItems: 'center', gap: 2 }}>
              <UserAvatar avatarUrl={profile.avatarUrl} displayName={profile.displayName} size="lg" />
              <Box sx={{ minWidth: 0, flex: '1 1 176px' }}>
                <Typography sx={{ color: 'primary.main', fontSize: '0.75rem', fontWeight: 700, letterSpacing: '0.1em', textTransform: 'uppercase' }}>
                  {isOwnProfile ? t('profile.own') : t('profile.public')}
                </Typography>
                <Typography
                  component="h1"
                  id="profile-title"
                  sx={{ mt: 0.5, color: 'var(--color-heading)', fontSize: { xs: '1.5rem', sm: '1.875rem' }, fontWeight: 800, letterSpacing: '-0.025em', overflowWrap: 'break-word' }}
                >
                  {profile.displayName}
                </Typography>
              </Box>
              {isOwnProfile ? (
                <Stack direction="row" sx={{ flexWrap: 'wrap', gap: 1.5, ml: { sm: 'auto' }, width: { xs: '100%', sm: 'auto' } }}>
                  <Button component={Link} to={appRoutes.account} variant="outlined">{t('profile.edit')}</Button>
                  <Button component={Link} to={appRoutes.myTopics} variant="contained">{t('profile.myContent')}</Button>
                </Stack>
              ) : (
                <Box sx={{ ml: { sm: 'auto' }, width: { xs: '100%', sm: 'auto' } }}>
                  <Button loading={follow.isBusy} onClick={() => void follow.toggle()} variant={profile.isFollowedByViewer ? 'outlined' : 'contained'}>
                    {profile.isFollowedByViewer ? t('profile.following') : t('profile.follow')}
                  </Button>
                </Box>
              )}
            </Stack>
            {profile.bio && (
              <Typography sx={{ mt: 2.5, maxWidth: 672, color: 'text.primary', lineHeight: '1.5rem', whiteSpace: 'pre-line' }} variant="body2">{profile.bio}</Typography>
            )}
            {follow.error && <Typography color="error" role="alert" sx={{ mt: 2 }} variant="body2">{follow.error}</Typography>}
          </Panel>

          <ProfileSidebar profile={profile} />
          <ProfileContent isOwnProfile={isOwnProfile} profile={profile} />
        </div>
      )}
    </PageShell>
  )
}
