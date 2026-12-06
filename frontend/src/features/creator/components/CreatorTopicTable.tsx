import Button from '@mui/material/Button'
import TextField from '@mui/material/TextField'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { Pager } from '../../../shared/components/Pager'
import type { CreatorTopicPage, CreatorTopicSort } from '../types/creator'
import { creatorSorts } from '../utils/creatorMetrics'

interface CreatorTopicTableProps {
  data: CreatorTopicPage
  days: number
  sort: CreatorTopicSort
  onSortChange: (sort: CreatorTopicSort) => void
  onPageChange: (page: number) => void
}

const numberFormat = new Intl.NumberFormat('vi-VN')
const dateFormat = new Intl.DateTimeFormat('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })

// Số liệu từng bài công khai: lượt đọc trong kỳ và các tổng của bài.
export const CreatorTopicTable = ({ data, days, sort, onSortChange, onPageChange }: CreatorTopicTableProps) => (
  <section aria-labelledby="creator-topics-title" className="creator-panel">
    <div className="creator-panel__header">
      <div>
        <h2 id="creator-topics-title">Số liệu từng bài</h2>
        <p>{data.totalItems} bài đang công khai</p>
      </div>
      {data.totalItems > 0 && (
        <TextField
          fullWidth={false}
          label="Sắp xếp"
          onChange={(event) => onSortChange(event.target.value as CreatorTopicSort)}
          select
          size="small"
          slotProps={{ select: { native: true }, inputLabel: { shrink: true } }}
          sx={{ minWidth: 190 }}
          value={sort}
        >
          {creatorSorts.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}
        </TextField>
      )}
    </div>

    {data.totalItems === 0 ? (
      <div className="creator-empty">
        <p>Bạn chưa có bài công khai nào. Khi bài được đăng, số liệu của từng bài sẽ hiện ở đây.</p>
        <Button component={Link} to={appRoutes.write} variant="contained">Viết bài đầu tiên</Button>
      </div>
    ) : (
      <>
        <div className="creator-table-scroll">
          <table className="creator-table">
            <thead>
              <tr>
                <th scope="col">Bài</th>
                <th scope="col">Đọc {days} ngày</th>
                <th scope="col">Tổng lượt đọc</th>
                <th scope="col">Câu trả lời</th>
                <th scope="col">Bình chọn tốt</th>
                <th scope="col">Lượt lưu</th>
              </tr>
            </thead>
            <tbody>
              {data.items.map((topic) => (
                <tr key={topic.id}>
                  <th scope="row">
                    <Link className="creator-table__title" to={appRoutes.topic(topic.id)}>{topic.title}</Link>
                    <span className="creator-table__meta">
                      {topic.type === 'Question' ? 'Câu hỏi' : 'Bài viết'} · {dateFormat.format(new Date(topic.publishedAtUtc))}
                    </span>
                  </th>
                  <td>{numberFormat.format(topic.periodViewCount)}</td>
                  <td>{numberFormat.format(topic.viewCount)}</td>
                  <td>{numberFormat.format(topic.answerCount)}</td>
                  <td>
                    {topic.scoreHidden
                      ? <span className="creator-table__hidden" title="Điểm được ẩn trong 2 giờ đầu sau khi đăng">Đang ẩn</span>
                      : numberFormat.format(topic.upvoteCount)}
                  </td>
                  <td>{numberFormat.format(topic.bookmarkCount)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Pager label="Phân trang số liệu bài" onChange={onPageChange} page={data.page} totalPages={data.totalPages} />
      </>
    )}
  </section>
)
