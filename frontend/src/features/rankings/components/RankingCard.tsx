import Button from '@mui/material/Button'
import type { ReactNode } from 'react'
import { formatUpdatedAt } from '../utils/rankingLogic'

interface RankingCardProps {
  titleId: string
  title: string
  // Bộ lọc nằm giữa tiêu đề và danh sách (ví dụ các chuyên mục).
  filters?: ReactNode
  generatedAtUtc: string | null
  isLoading: boolean
  // Đang tải bảng mới khi đổi bộ lọc; bảng cũ vẫn hiện nhưng mờ đi.
  isUpdating: boolean
  error: string | null
  onRetry: () => void
  isEmpty: boolean
  emptyText: string
  // Phần cuối thẻ, ví dụ liên kết "Xem bảng xếp hạng".
  footer?: ReactNode
  children: ReactNode
}

// Khung chung của một bảng xếp hạng: tiêu đề, giờ cập nhật, các trạng thái đang tải / lỗi / trống.
export const RankingCard = ({
  titleId,
  title,
  filters,
  generatedAtUtc,
  isLoading,
  isUpdating,
  error,
  onRetry,
  isEmpty,
  emptyText,
  footer,
  children,
}: RankingCardProps) => (
  <section aria-busy={isLoading || isUpdating} aria-labelledby={titleId} className="ranking-card">
    <div className="ranking-card__header">
      <h2 id={titleId}>{title}</h2>
      {generatedAtUtc && <span className="ranking-card__updated">{formatUpdatedAt(generatedAtUtc)}</span>}
    </div>
    {filters}
    {isLoading && <p className="ranking-card__state" role="status">Đang tải bảng xếp hạng…</p>}
    {!isLoading && error && (
      <div className="ranking-card__state" role="alert">
        <p>{error}</p>
        <Button onClick={onRetry} size="small" variant="outlined">Thử lại</Button>
      </div>
    )}
    {!isLoading && !error && isEmpty && <p className="ranking-card__state">{emptyText}</p>}
    {!isLoading && !error && !isEmpty && (
      <div className={isUpdating ? 'ranking-card__body ranking-card__body--updating' : 'ranking-card__body'}>{children}</div>
    )}
    {footer}
  </section>
)
