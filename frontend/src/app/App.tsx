import { lazy, Suspense } from 'react'
import { I18nextProvider, useTranslation } from 'react-i18next'
import { BrowserRouter, Route, Routes, Navigate } from 'react-router-dom'
import { NotFoundPage } from './NotFoundPage'
import { ProtectedRoute } from '../features/auth/components/ProtectedRoute'
import { AuthRequiredDialogHost } from '../features/auth/components/AuthRequiredDialogHost'
import { ScrollManager } from '../shared/layout/ScrollManager'
import { SiteLayout } from '../shared/layout/SiteLayout'
import { AccountPage } from '../features/members/pages/AccountPage'
import { HomePage } from '../features/home/pages/HomePage'
import { LoginPage } from '../features/auth/pages/LoginPage'
import { RegisterPage } from '../features/auth/pages/RegisterPage'
import { TopicDetailPage } from '../features/topics/pages/TopicDetailPage'
import { PublicProfilePage } from '../features/members/pages/PublicProfilePage'
import { MyTopicsPage } from '../features/topics/pages/MyTopicsPage'
import { SavedTopicsPage } from '../features/interactions/pages/SavedTopicsPage'
import { NotificationsPage } from '../features/notifications/pages/NotificationsPage'
import { ActivityPage } from '../features/members/pages/ActivityPage'
import { SkillCommunityPage } from '../features/members/pages/SkillCommunityPage'
import { CommunitiesPage } from '../features/members/pages/CommunitiesPage'
import { RankingsPage } from '../features/rankings/pages/RankingsPage'
import { FollowMembersPage } from '../features/members/pages/FollowMembersPage'
import { MyReportsPage } from '../features/reports/pages/MyReportsPage'
import { ForgotPasswordPage } from '../features/auth/pages/ForgotPasswordPage'
import { ResetPasswordPage } from '../features/auth/pages/ResetPasswordPage'
import { VerifyEmailPage } from '../features/auth/pages/VerifyEmailPage'
import i18n from '../shared/i18n/i18n'
import { appRoutes } from './appRoutes'

// Trang chính sách ít người mở, nên chỉ tải khi cần.
const LegalPage = lazy(() => import('../features/legal/pages/LegalPage').then((module) => ({ default: module.LegalPage })))
const WriteTopicPage = lazy(() => import('../features/topics/pages/WriteTopicPage').then((module) => ({
  default: module.WriteTopicPage,
})))

// The admin area is only downloaded when an administrator opens it, so visitors do not pay for its pages and charts.
const CreatorCenterPage = lazy(() => import('../features/creator/pages/CreatorCenterPage').then((module) => ({
  default: module.CreatorCenterPage,
})))
const AdminLayout = lazy(() => import('../features/admin/components/AdminLayout').then((module) => ({ default: module.AdminLayout })))
const AdminAccountsPage = lazy(() => import('../features/admin/pages/AdminAccountsPage').then((module) => ({ default: module.AdminAccountsPage })))
const AdminAuditPage = lazy(() => import('../features/admin/pages/AdminAuditPage').then((module) => ({ default: module.AdminAuditPage })))
const AdminBannedWordsPage = lazy(() => import('../features/admin/pages/AdminBannedWordsPage').then((module) => ({ default: module.AdminBannedWordsPage })))
const AdminBannersPage = lazy(() => import('../features/admin/pages/AdminBannersPage').then((module) => ({ default: module.AdminBannersPage })))
const AdminMediaPage = lazy(() => import('../features/admin/pages/AdminMediaPage').then((module) => ({ default: module.AdminMediaPage })))
const AdminCategoriesPage = lazy(() => import('../features/admin/pages/AdminCategoriesPage').then((module) => ({ default: module.AdminCategoriesPage })))
const AdminOverviewPage = lazy(() => import('../features/admin/pages/AdminOverviewPage').then((module) => ({ default: module.AdminOverviewPage })))
const AdminReportsPage = lazy(() => import('../features/admin/pages/AdminReportsPage').then((module) => ({ default: module.AdminReportsPage })))
const AdminTagsPage = lazy(() => import('../features/admin/pages/AdminTagsPage').then((module) => ({ default: module.AdminTagsPage })))
const AdminTopicsPage = lazy(() => import('../features/admin/pages/AdminTopicsPage').then((module) => ({ default: module.AdminTopicsPage })))

// Khu quản trị không dịch: luôn tiếng Việt, kể cả khi người dùng đang xem trang ở tiếng Anh.
const vietnameseI18n = i18n.cloneInstance({ lng: 'vi' })

const App = () => {
  const { t } = useTranslation(['home', 'layout'])
  return (
    <BrowserRouter>
      <ScrollManager />
      <Routes>
        <Route element={<SiteLayout />}>
          <Route index element={<HomePage fixedType="Article" showHighlights showTour title={t('home:pages.home.title')} description={t('home:pages.home.description')} />} />
          <Route
            path="search"
            element={<HomePage title={t('home:pages.search.title')} description={t('home:pages.search.description')} />}
          />
          <Route
            path="articles"
            element={<HomePage fixedType="Article" title={t('home:pages.articles.title')} description={t('home:pages.articles.description')} />}
          />
          <Route
            path="questions"
            element={<HomePage fixedType="Question" title={t('home:pages.questions.title')} description={t('home:pages.questions.description')} />}
          />
          <Route
            path="discussions"
            element={<HomePage sort="discussion" title={t('home:pages.discussions.title')} description={t('home:pages.discussions.description')} />}
          />
          <Route path="topics/:id" element={<TopicDetailPage />} />
          <Route path="members/:userId" element={<PublicProfilePage />} />
          <Route path="members/:userId/followers" element={<FollowMembersPage kind="followers" />} />
          <Route path="members/:userId/following" element={<FollowMembersPage kind="following" />} />
          <Route
            path="write"
            element={
              <ProtectedRoute>
                <Suspense fallback={<div className="route-status">{t('layout:loading.editor')}</div>}>
                  <WriteTopicPage />
                </Suspense>
              </ProtectedRoute>
            }
          />
          <Route
            path="topics/:id/edit"
            element={
              <ProtectedRoute>
                <Suspense fallback={<div className="route-status">{t('layout:loading.editTopic')}</div>}>
                  <WriteTopicPage />
                </Suspense>
              </ProtectedRoute>
            }
          />
          <Route
            path="my-topics"
            element={
              <ProtectedRoute>
                <MyTopicsPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="saved"
            element={<ProtectedRoute><SavedTopicsPage /></ProtectedRoute>}
          />
          <Route
            path="starred"
            element={<Navigate replace to={appRoutes.saved} />}
          />
          <Route
            path="account"
            element={
              <ProtectedRoute>
                <AccountPage />
              </ProtectedRoute>
            }
          />
          <Route path="notifications" element={<ProtectedRoute><NotificationsPage /></ProtectedRoute>} />
          <Route path="activity" element={<ProtectedRoute><ActivityPage /></ProtectedRoute>} />
          <Route
            path="creator"
            element={
              <ProtectedRoute>
                <Suspense fallback={<div className="route-status">{t('layout:loading.creator')}</div>}>
                  <CreatorCenterPage />
                </Suspense>
              </ProtectedRoute>
            }
          />
          <Route path="reports" element={<ProtectedRoute><MyReportsPage /></ProtectedRoute>} />
          <Route path="communities" element={<CommunitiesPage />} />
          <Route path="rankings" element={<RankingsPage />} />
          <Route path="privacy" element={<LegalPage kind="privacy" />} />
          <Route path="terms" element={<LegalPage kind="terms" />} />
          <Route path="skills/:tagId" element={<SkillCommunityPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Route>
        <Route
          path="admin"
          element={
            <ProtectedRoute requiredRole="Administrator">
              <I18nextProvider i18n={vietnameseI18n}>
                <Suspense fallback={<div className="route-status">{t('layout:loading.admin')}</div>}>
                  <AdminLayout />
                </Suspense>
              </I18nextProvider>
            </ProtectedRoute>
          }
        >
          <Route index element={<AdminOverviewPage />} />
          <Route path="topics" element={<AdminTopicsPage />} />
          <Route path="reports" element={<AdminReportsPage />} />
          <Route path="media" element={<AdminMediaPage />} />
          <Route path="categories" element={<AdminCategoriesPage />} />
          <Route path="tags" element={<AdminTagsPage />} />
          <Route path="banners" element={<AdminBannersPage />} />
          <Route path="banned-words" element={<AdminBannedWordsPage />} />
          <Route path="accounts" element={<AdminAccountsPage />} />
          <Route path="audit-logs" element={<AdminAuditPage />} />
        </Route>
        <Route path="login" element={<LoginPage />} />
        <Route path="register" element={<RegisterPage />} />
        <Route path="forgot-password" element={<ForgotPasswordPage />} />
        <Route path="reset-password" element={<ResetPasswordPage />} />
        <Route path="verify-email" element={<VerifyEmailPage />} />
      </Routes>
      <AuthRequiredDialogHost />
    </BrowserRouter>
  )
}

export default App
