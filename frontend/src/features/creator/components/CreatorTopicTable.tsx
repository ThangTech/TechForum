import Button from '@mui/material/Button'
import TextField from '@mui/material/TextField'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { Pager } from '../../../shared/components/Pager'
import type { CreatorTopicPage, CreatorTopicSort } from '../types/creator'
import { creatorSorts } from '../utils/creatorMetrics'
import { useTranslation } from 'react-i18next'
import { formatDate, formatNumber } from '../../../shared/i18n/format'

interface CreatorTopicTableProps {
  data: CreatorTopicPage
  days: number
  sort: CreatorTopicSort
  onSortChange: (sort: CreatorTopicSort) => void
  onPageChange: (page: number) => void
}


// Số liệu từng bài công khai: lượt đọc trong kỳ và các tổng của bài.
export const CreatorTopicTable = ({ data, days, sort, onSortChange, onPageChange }: CreatorTopicTableProps) => {
  const { t } = useTranslation(['creator', 'topics'])
  return (
    <section aria-labelledby="creator-topics-title" className="creator-panel">
      <div className="creator-panel__header">
        <div>
          <h2 id="creator-topics-title">{t('table.title')}</h2>
          <p>{t('table.count', { count: data.totalItems })}</p>
        </div>
        {data.totalItems > 0 && (
          <TextField
            fullWidth={false}
            label={t('table.sort')}
            onChange={(event) => onSortChange(event.target.value as CreatorTopicSort)}
            select
            size="small"
            slotProps={{ select: { native: true }, inputLabel: { shrink: true } }}
            sx={{ minWidth: 190 }}
            value={sort}
          >
            {creatorSorts.map((option) => <option key={option} value={option}>{t(`sorts.${option}`)}</option>)}
          </TextField>
        )}
      </div>

      {data.totalItems === 0 ? (
        <div className="creator-empty">
          <p>{t('table.empty')}</p>
          <Button component={Link} to={appRoutes.write} variant="contained">{t('table.writeFirst')}</Button>
        </div>
      ) : (
        <>
          <div className="creator-table-scroll">
            <table className="creator-table">
              <thead>
                <tr>
                  <th scope="col">{t('table.topic')}</th>
                  <th scope="col">{t('table.periodViews', { count: days })}</th>
                  <th scope="col">{t('table.totalViews')}</th>
                  <th scope="col">{t('table.answers')}</th>
                  <th scope="col">{t('table.upvotes')}</th>
                  <th scope="col">{t('table.bookmarks')}</th>
                </tr>
              </thead>
              <tbody>
                {data.items.map((topic) => (
                  <tr key={topic.id}>
                    <th scope="row">
                      <Link className="creator-table__title" to={appRoutes.topic(topic.id)}>{topic.title}</Link>
                      <span className="creator-table__meta">
                        {topic.type === 'Question' ? t('topics:types.question') : t('topics:types.article')} · {formatDate(topic.publishedAtUtc, { day: '2-digit', month: '2-digit', year: 'numeric' })}
                      </span>
                    </th>
                    <td>{formatNumber(topic.periodViewCount)}</td>
                    <td>{formatNumber(topic.viewCount)}</td>
                    <td>{formatNumber(topic.answerCount)}</td>
                    <td>
                      {topic.scoreHidden
                        ? <span className="creator-table__hidden" title={t('table.hiddenTitle')}>{t('table.hidden')}</span>
                        : formatNumber(topic.upvoteCount)}
                    </td>
                    <td>{formatNumber(topic.bookmarkCount)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <Pager label={t('table.pagination')} onChange={onPageChange} page={data.page} totalPages={data.totalPages} />
        </>
      )}
    </section>
  )
}
