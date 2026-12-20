import { useQueryClient } from '@tanstack/react-query'
import type { AuditFilters } from '../types/adminOverview'
import type { AdminReportFilters } from '../../reports/types/reports'
import type { TopicVisibility, AdminTopicSort } from '../types/adminTopics'
import type { TopicType } from '../../topics/types/topics'
import { useUserScope, userKey } from '../../auth/hooks/userScope'

export interface AdminAccountParams {
  keyword: string
  page: number
  pageSize: number
  status: string
  role: string
}

export interface AdminTopicParams {
  keyword: string
  type: '' | TopicType
  visibility: TopicVisibility
  categoryId?: string
  sort: AdminTopicSort
  page: number
  pageSize: number
}

// All data of the administration area is stored under ['user', userId, 'admin', ...].
export const adminKeys = {
  all: (scope: string) => userKey(scope, 'admin'),
  categories: (scope: string) => [...adminKeys.all(scope), 'categories'] as const,
  tags: (scope: string) => [...adminKeys.all(scope), 'tags'] as const,
  banners: (scope: string) => [...adminKeys.all(scope), 'banners'] as const,
  bannedWords: (scope: string) => [...adminKeys.all(scope), 'banned-words'] as const,
  pendingMedia: (scope: string, page: number, pageSize: number) =>
    [...adminKeys.all(scope), 'pending-media', { page, pageSize }] as const,
  accounts: (scope: string, params: AdminAccountParams) =>
    [...adminKeys.all(scope), 'accounts', params] as const,
  punishments: (scope: string, userId: string) => [...adminKeys.all(scope), 'punishments', userId] as const,
  administrators: (scope: string) => [...adminKeys.all(scope), 'administrators'] as const,
  reports: (scope: string, filters: AdminReportFilters, page: number, pageSize: number) =>
    [...adminKeys.all(scope), 'reports', { ...filters, page, pageSize }] as const,
  topics: (scope: string, params: AdminTopicParams) =>
    [...adminKeys.all(scope), 'topics', params] as const,
  topicDetail: (scope: string, topicId: string) =>
    [...adminKeys.all(scope), 'topic', topicId] as const,
  dashboard: (scope: string, startDate: string, endDate: string) =>
    [...adminKeys.all(scope), 'dashboard', { startDate, endDate }] as const,
  audit: (scope: string, filters: AuditFilters) => [...adminKeys.all(scope), 'audit', filters] as const,
}

// An admin action can change several pages at once (the list, the audit log, the dashboard
// numbers), so after any admin action all administration data is loaded again when it is needed.
export const useInvalidateAdminData = () => {
  const queryClient = useQueryClient()
  const { scope } = useUserScope()

  return () => queryClient.invalidateQueries({ queryKey: adminKeys.all(scope) })
}

// The administration pages are only opened by signed-in administrators. Their data waits for the
// session restore, like all data of one user.
export const useAdminQueryState = () => {
  const { scope, isReady, isSignedIn } = useUserScope()
  return { scope, isEnabled: isReady && isSignedIn }
}
