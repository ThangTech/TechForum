import { Outlet } from 'react-router-dom'
import { EmailVerificationBanner } from '../../features/auth/components/EmailVerificationBanner'
import { MuteBanner } from '../../features/moderation/components/MuteBanner'
import { SiteFooter } from './SiteFooter'
import { SiteHeader } from './SiteHeader'

export const SiteLayout = () => {
  return (
    <div className="site-shell">
      <SiteHeader />
      <EmailVerificationBanner />
      <MuteBanner />
      <Outlet />
      <SiteFooter />
    </div>
  )
}
