import Autocomplete from '@mui/material/Autocomplete'
import Stack from '@mui/material/Stack'
import TextField from '@mui/material/TextField'
import type { Category } from '../../catalog/types/categories'
import type { Tag } from '../../catalog/types/tags'
import { useTranslation } from 'react-i18next'

const maxTagCount = 5

interface TopicTitleFieldProps {
  error?: string
  title: string
  onTitleChange: (value: string) => void
}

// Ô tiêu đề lớn, không viền như trang soạn bài của Juejin; người viết tập trung vào nội dung trước.
export const TopicTitleField = ({ error, title, onTitleChange }: TopicTitleFieldProps) => {
  const { t } = useTranslation('topics')
  return (
    <TextField
      error={Boolean(error)}
      fullWidth
      helperText={error ?? `${title.length}/200`}
      id="topic-title"
      onChange={(event) => onTitleChange(event.target.value)}
      placeholder={t('fields.titlePlaceholder')}
      slotProps={{
        htmlInput: { 'aria-label': t('fields.title'), maxLength: 200, style: { fontSize: '1.6rem', fontWeight: 700, fontFamily: 'var(--font-heading)' } },
      }}
      value={title}
      variant="standard"
    />
  )
}

interface TopicMetadataFieldsProps {
  categories: Category[]
  categoryId: string
  errors: Record<string, string[]>
  summary: string
  tagIds: string[]
  tags: Tag[]
  onCategoryChange: (value: string) => void
  onSummaryChange: (value: string) => void
  onTagIdsChange: (ids: string[]) => void
}

// Cột cài đặt bên phải: chuyên mục, thẻ và tóm tắt.
export const TopicMetadataFields = ({
  categories,
  categoryId,
  errors,
  summary,
  tagIds,
  tags,
  onCategoryChange,
  onSummaryChange,
  onTagIdsChange,
}: TopicMetadataFieldsProps) => {
  const { t } = useTranslation('topics')
  const firstError = (field: string) => errors[field]?.[0]
  const selectedTags = tags.filter((tag) => tagIds.includes(tag.id))

  return (
    <Stack spacing={2.5}>
      <TextField
        error={Boolean(firstError('categoryId'))}
        helperText={firstError('categoryId')}
        id="topic-category"
        label={t('fields.category')}
        onChange={(event) => onCategoryChange(event.target.value)}
        select
        slotProps={{ select: { native: true } }}
        value={categoryId}
      >
        {categories.map((category) => <option key={category.id} value={category.id}>{category.name}</option>)}
      </TextField>
      <Autocomplete
        getOptionDisabled={(option) => tagIds.length >= maxTagCount && !tagIds.includes(option.id)}
        getOptionLabel={(option) => `#${option.name}`}
        multiple
        noOptionsText={t('fields.noTags')}
        onChange={(_, value) => onTagIdsChange(value.map((tag) => tag.id))}
        options={tags}
        renderInput={(parameters) => (
          <TextField
            {...parameters}
            error={Boolean(firstError('tagIds'))}
            helperText={firstError('tagIds') ?? t('fields.tagsHelp', { max: maxTagCount, selected: tagIds.length })}
            label={t('fields.tags')}
          />
        )}
        value={selectedTags}
      />
      <TextField
        error={Boolean(firstError('summary'))}
        helperText={firstError('summary') ?? `${summary.length}/500`}
        id="topic-summary"
        label={t('fields.summary')}
        minRows={4}
        multiline
        onChange={(event) => onSummaryChange(event.target.value)}
        placeholder={t('fields.summaryPlaceholder')}
        slotProps={{ htmlInput: { maxLength: 500 } }}
        value={summary}
      />
    </Stack>
  )
}
