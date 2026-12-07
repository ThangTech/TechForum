import Chip from '@mui/material/Chip'
import type { TopicType } from '../types/topics'
import { useTranslation } from 'react-i18next'

interface TopicTypeBadgeProps {
  type: TopicType
}

export const TopicTypeBadge = ({ type }: TopicTypeBadgeProps) => {
  const { t } = useTranslation('topics')
  return (
    <Chip
      label={t(`types.${type}`)}
      size="small"
      sx={type === 'question'
        ? { bgcolor: 'var(--color-question-soft)', color: 'var(--color-question)', fontWeight: 700 }
        : { bgcolor: 'var(--color-primary-soft)', color: 'var(--color-primary-dark)', fontWeight: 700 }}
    />
  )
}
