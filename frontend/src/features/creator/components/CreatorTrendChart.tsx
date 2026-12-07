import { LineChart } from '@mui/x-charts/LineChart'
import { useThemeMode } from '../../../shared/theme/themeModeState'
import type { CreatorDay } from '../types/creator'
import { fullDate, getCreatorMetrics, shortDate, type CreatorMetricInfo } from '../utils/creatorMetrics'
import { useTranslation } from 'react-i18next'
import { formatNumber } from '../../../shared/i18n/format'

interface CreatorTrendChartProps {
  metric: CreatorMetricInfo
  days: number
  series: CreatorDay[]
}

// Một đường duy nhất (số liệu đang chọn) theo ngày; tiêu đề đã gọi tên nên không cần chú thích màu.
// Bảng số liệu từng ngày nằm ngay dưới cho người không xem được biểu đồ.
export const CreatorTrendChart = ({ metric, days, series }: CreatorTrendChartProps) => {
  const { t } = useTranslation('creator')
  const creatorMetrics = getCreatorMetrics()
  const { colors } = useThemeMode()
  const values = series.map((day) => day[metric.key])
  const isQuiet = values.every((value) => value === 0)
  // Khoảng 8 nhãn ngày trên trục, dù xem 7 hay 90 ngày.
  const labelStep = Math.max(1, Math.ceil(series.length / 8))

  return (
    <section aria-labelledby="creator-trend-title" className="creator-panel">
      <div className="creator-panel__header">
        <div>
          <h2 id="creator-trend-title">{t('trend.title', { metric: metric.label })}</h2>
          <p>{metric.hint}</p>
        </div>
      </div>
      {isQuiet && (
        <p className="creator-trend__quiet">{t('trend.quiet', { metric: metric.label.toLowerCase(), days })}</p>
      )}
      <div className="creator-trend__chart">
        <LineChart
          height={260}
          hideLegend
          margin={{ left: 4, right: 16, top: 16, bottom: 4 }}
          series={[{
            data: values,
            label: metric.label,
            color: colors.primary,
            area: true,
            showMark: false,
            curve: 'monotoneX',
            valueFormatter: (value) => formatNumber(value ?? 0),
          }]}
          // Vùng dưới đường chỉ tô nhạt để đường 2px là thứ người xem đọc.
          sx={{ '& .MuiLineChart-area': { fillOpacity: 0.12 } }}
          xAxis={[{
            scaleType: 'point',
            data: series.map((day) => day.date),
            valueFormatter: (value: string) => shortDate(value),
            tickLabelInterval: (_value: string, index: number) => index % labelStep === 0,
          }]}
          // Cả kỳ bằng 0 thì cho trục từ 0 tới 1 để đường nằm sát đáy thay vì lơ lửng giữa khung.
          yAxis={[{ min: 0, max: isQuiet ? 1 : undefined, tickMinStep: 1 }]}
        />
      </div>
      <details className="creator-trend__table">
        <summary>{t('trend.daily')}</summary>
        <div className="creator-table-scroll">
          <table className="creator-table creator-table--compact">
            <thead>
              <tr>
                <th scope="col">{t('trend.date')}</th>
                {creatorMetrics.map((info) => <th key={info.key} scope="col">{info.label}</th>)}
              </tr>
            </thead>
            <tbody>
              {[...series].reverse().map((day) => (
                <tr key={day.date}>
                  <th scope="row">{fullDate(day.date)}</th>
                  {creatorMetrics.map((info) => <td key={info.key}>{formatNumber(day[info.key])}</td>)}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </details>
    </section>
  )
}
