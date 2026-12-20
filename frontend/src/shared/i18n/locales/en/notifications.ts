import type { viNotifications } from '../vi/notifications'

export const enNotifications: typeof viNotifications = {
  bell: 'Notifications',
  bellUnread: 'Notifications, {{count}} unread',
  title: 'Notifications',
  eyebrow: 'Personal account',
  unread_one: '{{count}} unread notification',
  unread_other: '{{count}} unread notifications',
  myReports: 'Follow my reports',
  closeDetail: 'Close details',
  loading: 'Loading notifications…',
  empty: 'You have no notifications yet.',
  unreadDot: 'Unread',
  tabs: {
    all: 'All',
    unread: 'Unread ({{count}})',
  },
  markAllRead: 'Mark all as read',
  viewAll: 'See all notifications',
  emptyUnread: 'You have read everything.',
  markReadError: 'Could not mark it as read.',
  openError: 'Could not open the notification.',
  loadError: 'Could not load notifications.',
  invalid: 'The API returned an invalid notification list.',
}
