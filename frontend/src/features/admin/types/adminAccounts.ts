export interface AdminAccount {
  id: string
  displayName: string
  email: string
  createdAtUtc: string
  isLocked: boolean
  isAdministrator: boolean
  lockReason: string | null
  lockoutEndUtc: string | null
  // Lệnh cấm đăng bài đang áp dụng, null khi không bị cấm.
  mute: { reason: string; expiresAtUtc: string | null } | null
  emailConfirmed: boolean
  topicCount: number
  answerCount: number
  // Số nội dung của người này bị báo cáo và đã được chấp nhận là vi phạm.
  violationCount: number
}

export type PunishmentKind = 'lock' | 'mute'

export interface AccountPunishment {
  id: string
  actionType: 'Mute' | 'Ban'
  reason: string
  administratorName: string
  createdAtUtc: string
  expiresAtUtc: string | null
  endedAtUtc: string | null
}

export interface AdminAccountPage {
  items: AdminAccount[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}
