import { lazy, Suspense } from 'react'
import { useTranslation } from 'react-i18next'
import { Link, NavLink, useLocation } from 'react-router-dom'
import { useAuth } from '../../features/auth/hooks/authState'
import { appRoutes } from '../../app/appRoutes'
import { NotificationLink } from '../../features/notifications/components/NotificationLink'
import { createAuthUrl } from '../../features/auth/utils/returnUrl'
import { HeaderSearch } from './HeaderSearch'
import { LanguageMenu } from './LanguageMenu'
import { ThemeModeToggle } from './ThemeModeToggle'

const AccountMenu = lazy(() => import('../../features/members/components/AccountMenu').then((module) => ({
  default: module.AccountMenu,
})))
const WriteMenu = lazy(() => import('./WriteMenu').then((module) => ({
  default: module.WriteMenu,
})))

export const SiteHeader = () => {
  const { t } = useTranslation('layout')
  const { user, isLoading } = useAuth()
  const location = useLocation()
  const returnUrl = `${location.pathname}${location.search}${location.hash}`
  const isArticlePage = location.pathname === '/' || location.pathname === appRoutes.articles

  return (
    <header className="site-header">
      <a className="skip-link" href="#main-content">{t('header.skipToContent')}</a>
      <div className="header-bar">
        <NavLink className="brand" to={appRoutes.home} aria-label={t('header.brandLabel')}>
          Tech<span>Forum</span>
        </NavLink>

        <nav className="primary-nav" aria-label={t('header.mainNavigation')} data-tour="content-types">
          <Link to={appRoutes.articles} className={isArticlePage ? 'active' : undefined} aria-current={isArticlePage ? 'page' : undefined}>{t('header.articles')}</Link>
          <NavLink to={appRoutes.questions}>{t('header.questions')}</NavLink>
          <NavLink to={appRoutes.discussions}>{t('header.discussions')}</NavLink>
          <NavLink to={appRoutes.communities}>{t('header.communities')}</NavLink>
          <NavLink className="primary-nav__extra" to={appRoutes.rankings}>{t('header.rankings')}</NavLink>
        </nav>

        <HeaderSearch />

        {/* Nút Viết là một ô riêng của header: máy tính đặt nó cạnh nhóm tài khoản, điện thoại đưa nó xuống
            cùng hàng với menu Bài viết, Hỏi đáp... để hàng trên không bị tràn xuống dòng. */}
        <span className="header-write">
          <Suspense fallback={<span className="account-loading">…</span>}><WriteMenu /></Suspense>
        </span>

        <div className="account-actions" data-tour="account">
          {isLoading ? (
            <span className="account-loading" role="status">{t('header.checkingSession')}</span>
          ) : user ? (
            <>
              <NotificationLink />
              <Suspense fallback={<span className="account-loading">{t('header.loadingAccount')}</span>}>
                <AccountMenu />
              </Suspense>
            </>
          ) : (
            <>
              <NavLink className="header-link" to={createAuthUrl(appRoutes.login, returnUrl)}>{t('header.signIn')}</NavLink>
              <NavLink className="header-register" to={createAuthUrl(appRoutes.register, returnUrl)}>{t('header.register')}</NavLink>
            </>
          )}
          <LanguageMenu />
          <ThemeModeToggle />
        </div>
      </div>

    </header>
  )
}
