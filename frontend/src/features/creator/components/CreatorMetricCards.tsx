import type { CreatorMetricKey } from '../types/creator'
import type { CreatorMetricInfo, MetricChange } from '../utils/creatorMetrics'

export interface CreatorMetricCard extends CreatorMetricInfo {
  // Số trong khoảng đã chọn và tổng tới nay.
  value: number
  total: number
  change: MetricChange
}

interface CreatorMetricCardsProps {
  cards: CreatorMetricCard[]
  selected: CreatorMetricKey
  onSelect: (key: CreatorMetricKey) => void
}

const numberFormat = new Intl.NumberFormat('vi-VN')

// Năm thẻ số liệu của kỳ đang xem; bấm một thẻ để biểu đồ bên dưới đổi sang số liệu đó.
export const CreatorMetricCards = ({ cards, selected, onSelect }: CreatorMetricCardsProps) => (
  <div aria-label="Số liệu trong kỳ, chọn một số liệu để xem biểu đồ" className="creator-metrics" role="group">
    {cards.map((card) => {
      const isSelected = card.key === selected
      return (
        <button
          aria-pressed={isSelected}
          className={`creator-metric${isSelected ? ' creator-metric--selected' : ''}`}
          key={card.key}
          onClick={() => onSelect(card.key)}
          type="button"
        >
          <span className="creator-metric__label">{card.label}</span>
          <strong className="creator-metric__value">{numberFormat.format(card.value)}</strong>
          <span className={`creator-metric__change creator-metric__change--${card.change.tone}`}>
            {card.change.tone !== 'same' && <span aria-hidden="true">{card.change.tone === 'up' ? '▲ ' : '▼ '}</span>}
            {card.change.text}
          </span>
          <span className="creator-metric__total">Tổng: {numberFormat.format(card.total)}</span>
        </button>
      )
    })}
  </div>
)
