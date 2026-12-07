import type { CreatorMetricKey } from '../types/creator'
import type { CreatorMetricInfo, MetricChange } from '../utils/creatorMetrics'
import { useTranslation } from 'react-i18next'
import { formatNumber } from '../../../shared/i18n/format'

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

// Năm thẻ số liệu của kỳ đang xem; bấm một thẻ để biểu đồ bên dưới đổi sang số liệu đó.
export const CreatorMetricCards = ({ cards, selected, onSelect }: CreatorMetricCardsProps) => {
  const { t } = useTranslation('creator')
  return (
    <div aria-label={t('cards.label')} className="creator-metrics" role="group">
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
            <strong className="creator-metric__value">{formatNumber(card.value)}</strong>
            <span className={`creator-metric__change creator-metric__change--${card.change.tone}`}>
              {card.change.tone !== 'same' && <span aria-hidden="true">{card.change.tone === 'up' ? '▲ ' : '▼ '}</span>}
              {card.change.text}
            </span>
            <span className="creator-metric__total">{t('cards.total', { value: formatNumber(card.total) })}</span>
          </button>
        )
      })}
    </div>
  )
}
