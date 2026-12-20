import { useState } from 'react'
import { useActionFeedback } from '../../../shared/hooks/useActionFeedback'
import { useListParams } from '../../../shared/hooks/useListParams'
import { getErrorMessage } from '../../../shared/query/errorMessage'
import { isInitialLoading } from '../../../shared/query/status'
import { readChoice } from '../../../shared/utils/searchParams'
import type { AdminAccount, PunishmentKind } from '../types/adminAccounts'
import { isPunished } from '../utils/punishment'
import { useAuth } from '../../auth/hooks/authState'
import { useAdminAccounts, usePunishAccount, useSetAccountRole } from './accountQueries'

const PAGE_SIZE = 15

const punishmentMessages = {
  lock: { started: 'Đã khóa tài khoản và lưu lý do xử lý.', ended: 'Đã mở khóa tài khoản.' },
  mute: { started: 'Đã cấm đăng bài và báo cho thành viên.', ended: 'Đã gỡ cấm đăng bài.' },
}

export const ACCOUNT_FILTER_KEYS = ['keyword', 'status', 'role'] as const

// Everything the admin page of accounts does: the filtered list, locking, muting and changing the role of an account.
export const useAdminAccountsPage = () => {
  const list = useListParams()
  const keyword = list.read('keyword')
  const status = readChoice(list.params.get('status'), ['locked', 'unlocked', 'muted', 'unverified'] as const)
  const role = readChoice(list.params.get('role'), ['administrator', 'member'] as const)
  const feedback = useActionFeedback()
  const [punishing, setPunishing] = useState<{ account: AdminAccount; kind: PunishmentKind } | null>(null)
  const [roleTarget, setRoleTarget] = useState<AdminAccount | null>(null)
  const { user } = useAuth()
  const roleMutation = useSetAccountRole()

  const accountsQuery = useAdminAccounts({ keyword, page: list.page, pageSize: PAGE_SIZE, status, role })
  const punishMutation = usePunishAccount()
  const busyId = punishMutation.isPending
    ? punishMutation.variables.account.id
    : roleMutation.isPending ? roleMutation.variables.account.id : null

  const openPunishment = (account: AdminAccount, kind: PunishmentKind) => {
    feedback.setError(null)
    setPunishing({ account, kind })
  }

  const closePunishment = () => {
    feedback.setError(null)
    setPunishing(null)
  }

  const confirmPunishment = async (reason: string | null, expiresAtUtc: string | null) => {
    if (!punishing || busyId) return
    const messages = punishmentMessages[punishing.kind]
    // The list loads again after the change.
    const done = await feedback.run(() => punishMutation.mutateAsync({ ...punishing, reason, expiresAtUtc }), {
      success: (updated) => isPunished(updated, punishing.kind) ? messages.started : messages.ended,
      failure: 'Không thể cập nhật tài khoản.',
    })
    if (done) setPunishing(null)
  }

  const openRole = (account: AdminAccount) => {
    feedback.setError(null)
    setRoleTarget(account)
  }

  const closeRole = () => {
    feedback.setError(null)
    setRoleTarget(null)
  }

  const confirmRole = async (reason: string) => {
    if (!roleTarget || busyId) return
    const done = await feedback.run(() => roleMutation.mutateAsync({ account: roleTarget, reason }), {
      success: (updated) => updated.isAdministrator
        ? `Đã cấp quyền quản trị cho ${updated.displayName}.`
        : `Đã thu quyền quản trị của ${updated.displayName}.`,
      failure: 'Không thể đổi quyền tài khoản.',
    })
    if (done) setRoleTarget(null)
  }

  return {
    currentUserId: user?.id ?? null,
    filters: { keyword, status, role },
    submitFilters: list.submit,
    clearFilters: list.clear,
    changePage: list.changePage,
    data: accountsQuery.data ?? null,
    isLoading: isInitialLoading(accountsQuery),
    error: getErrorMessage(accountsQuery.error, 'Không thể tải danh sách tài khoản.'),
    retry: () => void accountsQuery.refetch(),
    busyId,
    // While the dialog is open, its error is shown inside it instead of above the list.
    feedback: { error: punishing || roleTarget ? null : feedback.error, success: feedback.success },
    roleChange: { account: roleTarget, isBusy: busyId !== null, error: feedback.error, open: openRole, close: closeRole, confirm: confirmRole },
    punishment: { target: punishing, isBusy: busyId !== null, error: feedback.error, open: openPunishment, close: closePunishment, confirm: confirmPunishment },
  }
}
