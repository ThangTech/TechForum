import { appRoutes } from '../../../app/appRoutes'

export const adminLinks = [
  { to: appRoutes.adminOverview, label: 'Tổng quan' },
  { to: appRoutes.adminTopics, label: 'Nội dung' },
  { to: appRoutes.adminReports, label: 'Báo cáo' },
  { to: appRoutes.adminMedia, label: 'Duyệt media' },
  { to: appRoutes.adminAccounts, label: 'Tài khoản' },
  { to: appRoutes.adminCategories, label: 'Chuyên mục' },
  { to: appRoutes.adminTags, label: 'Thẻ' },
  { to: appRoutes.adminBanners, label: 'Banner' },
  { to: appRoutes.adminBannedWords, label: 'Từ cấm' },
  { to: appRoutes.adminAudit, label: 'Nhật ký' },
]
