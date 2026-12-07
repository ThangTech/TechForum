import { formatDate } from '../../../shared/i18n/format'
import i18n from '../../../shared/i18n/i18n'
import type { DraftStatus } from '../types/drafts'

// The form is saved this long after the last key press.
export const AUTO_SAVE_DELAY_MS = 3000

// The time of a draft (with the day when asked), in the chosen language.
export const formatDraftTime = (iso: string, withDate = false): string => {
  const time = formatDate(iso, { hour: '2-digit', minute: '2-digit' })
  return withDate ? i18n.t('topics:draft.timeWithDate', { time, date: formatDate(iso, {}) }) : time
}

// The short text next to the buttons of the write form.
export const getDraftStatusText = (status: DraftStatus): string => {
  if (status.kind === 'saving') return i18n.t('topics:draft.saving')
  if (status.kind === 'saved') return i18n.t('topics:draft.saved', { time: formatDraftTime(status.at) })
  if (status.kind === 'error') return i18n.t('topics:draft.error')
  return ''
}
