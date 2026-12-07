import Button from '@mui/material/Button'
import MenuItem from '@mui/material/MenuItem'
import TextField from '@mui/material/TextField'
import { useState, type FormEvent } from 'react'
import type { TopicType } from '../types/topics'
import { Panel } from '../../../shared/components/Panel'
import { useTranslation } from 'react-i18next'

interface OwnTopicFiltersProps {
  initialKeyword: string
  initialType?: TopicType
  onApply: (keyword: string, type?: TopicType) => void
}

export const OwnTopicFilters = ({
  initialKeyword,
  initialType,
  onApply,
}: OwnTopicFiltersProps) => {
  const { t } = useTranslation('topics')
  const [keyword, setKeyword] = useState(initialKeyword)
  const [type, setType] = useState<TopicType | ''>(initialType ?? '')

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    onApply(keyword.trim(), type || undefined)
  }

  return (
    <Panel
      component="form"
      onSubmit={handleSubmit}
      sx={{ p: 2, display: 'grid', gap: 1.5, alignItems: 'center', gridTemplateColumns: { xs: '1fr', sm: '1fr 180px auto' }, overflow: 'visible' }}
    >
      <TextField
        id="my-topic-keyword"
        onChange={(event) => setKeyword(event.target.value)}
        placeholder={t('own.searchPlaceholder')}
        slotProps={{ htmlInput: { 'aria-label': t('own.searchLabel') } }}
        value={keyword}
      />
      <TextField
        id="my-topic-type"
        onChange={(event) => setType(event.target.value as TopicType | '')}
        select
        slotProps={{ select: { displayEmpty: true }, htmlInput: { 'aria-label': t('own.typeLabel') } }}
        value={type}
      >
        <MenuItem value="">{t('own.allTypes')}</MenuItem>
        <MenuItem value="article">{t('types.article')}</MenuItem>
        <MenuItem value="question">{t('types.question')}</MenuItem>
      </TextField>
      <Button type="submit" variant="contained">{t('own.filter')}</Button>
    </Panel>
  )
}
