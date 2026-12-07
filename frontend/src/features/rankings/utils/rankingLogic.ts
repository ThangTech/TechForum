import { formatDate } from '../../../shared/i18n/format'
import i18n from '../../../shared/i18n/i18n'
import type { RankingPeriod } from '../types/rankings'

export const defaultPeriod: RankingPeriod = 'week'

// Tên khoảng thời gian dùng chung với trang chủ (từ điển home, ranges.*).
export const rankingPeriods: RankingPeriod[] = ['day', 'week', 'month', 'all']

// Khoảng thời gian trên địa chỉ (?period=); giá trị lạ hoặc bỏ trống là tuần này.
export const parsePeriod = (value: string | null): RankingPeriod =>
  rankingPeriods.find((period) => period === value) ?? defaultPeriod

// "Cập nhật lúc 14:05": bảng được lưu đệm vài phút nên nói rõ số liệu tính lúc nào.
export const formatUpdatedAt = (generatedAtUtc: string): string =>
  i18n.t('rankings:card.updatedAt', { time: formatDate(generatedAtUtc, { hour: '2-digit', minute: '2-digit' }) })
