const ONE_SECOND_MS = 1000
// setTimeout không nhận khoảng chờ quá 24 ngày, nên thời hạn dài thì hỏi lại mỗi ngày.
const ONE_DAY_MS = 24 * 60 * 60 * 1000

// Số mili giây tới lúc hết hạn, hoặc false khi không có thời hạn.
export const timeUntilExpiry = (expiresAtUtc: string | null, now: number): number | false => {
  if (!expiresAtUtc) return false
  const remaining = Date.parse(expiresAtUtc) - now + ONE_SECOND_MS
  return Math.min(Math.max(remaining, ONE_SECOND_MS), ONE_DAY_MS)
}
