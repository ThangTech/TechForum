import type { AdminAccount, AccountPunishment, PunishmentKind } from '../types/adminAccounts'

// Khu quản trị chỉ dùng tiếng Việt nên ngày giờ không theo ngôn ngữ đang chọn.
export const formatAdminDateTime = (value: string): string => new Date(value).toLocaleString('vi-VN')

export const isPunished = (account: AdminAccount, kind: PunishmentKind): boolean =>
  kind === 'lock' ? account.isLocked : account.mute !== null

export const formatExpiry = (expiresAtUtc: string | null): string =>
  expiresAtUtc ? `Đến ${formatAdminDateTime(expiresAtUtc)}` : 'Vô thời hạn'

export const punishmentStatus = (item: AccountPunishment): string => {
  if (item.endedAtUtc) return `Đã gỡ ${formatAdminDateTime(item.endedAtUtc)}`
  if (item.expiresAtUtc && Date.parse(item.expiresAtUtc) <= Date.now()) return 'Đã hết hạn'
  return formatExpiry(item.expiresAtUtc)
}
