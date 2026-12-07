import { currentLocale } from '../../../shared/i18n/format'
import i18n from '../../../shared/i18n/i18n'
import type { ContentCheckResult } from '../types/moderation'

// The names of the three texts in a sentence. A form that has only one text gives its own words
// (an answer has only "nội dung").
export interface FieldLabels {
  title: string
  summary: string
  bodyHtml: string
}

// Tên mặc định theo ngôn ngữ đang chọn (từ điển topics, profanity.*).
export const defaultFieldLabels = (): FieldLabels => ({
  title: i18n.t('topics:profanity.title'),
  summary: i18n.t('topics:profanity.summary'),
  bodyHtml: i18n.t('topics:profanity.body'),
})

// The labels of the texts that the filter would change, in the order title, summary, body.
export const getChangedFieldLabels = (result: ContentCheckResult | undefined, labels: FieldLabels = defaultFieldLabels()): string[] => {
  if (!result?.hasProfanity) return []
  const changed: string[] = []
  if (result.title !== null) changed.push(labels.title)
  if (result.summary !== null) changed.push(labels.summary)
  if (result.bodyHtml !== null) changed.push(labels.bodyHtml)
  return changed
}

// "tiêu đề", "tiêu đề và nội dung", "tiêu đề, tóm tắt và nội dung" (tiếng Anh: "title, summary, and content").
export const joinLabels = (labels: string[]): string =>
  new Intl.ListFormat(currentLocale(), { style: 'long', type: 'conjunction' }).format(labels)

// The warning shown while writing, or null when there is nothing to warn about.
export const getNoticeText = (result: ContentCheckResult | undefined, labels: FieldLabels = defaultFieldLabels()): string | null => {
  const changed = getChangedFieldLabels(result, labels)
  if (changed.length === 0) return null
  const name = joinLabels(changed)
  return i18n.t('topics:profanity.notice', { name })
}
