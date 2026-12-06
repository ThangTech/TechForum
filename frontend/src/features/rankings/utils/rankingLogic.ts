import type { RankingPeriod } from '../types/rankings'

export const defaultPeriod: RankingPeriod = 'week'

export const rankingPeriods: [RankingPeriod, string][] = [
  ['day', 'Hôm nay'],
  ['week', 'Tuần này'],
  ['month', 'Tháng này'],
  ['all', 'Mọi thời đại'],
]

// Khoảng thời gian trên địa chỉ (?period=); giá trị lạ hoặc bỏ trống là tuần này.
export const parsePeriod = (value: string | null): RankingPeriod =>
  rankingPeriods.find(([period]) => period === value)?.[0] ?? defaultPeriod

// "Cập nhật lúc 14:05": bảng được lưu đệm vài phút nên nói rõ số liệu tính lúc nào.
export const formatUpdatedAt = (generatedAtUtc: string): string =>
  `Cập nhật lúc ${new Date(generatedAtUtc).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' })}`
