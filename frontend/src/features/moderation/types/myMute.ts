// Lệnh cấm đăng bài đang áp dụng cho thành viên. expiresAtUtc là null khi vô thời hạn.
export interface MyMute {
  reason: string
  expiresAtUtc: string | null
}
