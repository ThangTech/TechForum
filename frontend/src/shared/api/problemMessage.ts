import i18n from '../i18n/i18n'
import { viCommon } from '../i18n/locales/vi/common'
import type { ProblemLike } from '../types/problemMessage'

// The titles that ASP.NET gives by itself when nobody wrote another one.
const englishDefaultTitles = new Set([
  'One or more validation errors occurred.',
  'Bad Request',
  'Unauthorized',
  'Forbidden',
  'Not Found',
  'Method Not Allowed',
  'Not Acceptable',
  'Conflict',
  'Unsupported Media Type',
  'Unprocessable Entity',
  'Too Many Requests',
  'Internal Server Error',
  'Bad Gateway',
  'Service Unavailable',
  'Gateway Timeout',
])

// The messages that the framework writes for a field ("The Title field is required.", "The JSON value could not be converted...").
const frameworkMessagePattern = /^(The .+ field|The JSON value|A non-empty request body|The request field|The value '|Unexpected character|Failed to read)/

// Câu theo mã lỗi khi API không gửi câu nào dùng được (nằm trong từ điển common, theo ngôn ngữ đang chọn).
type KnownStatus = keyof typeof viCommon.errors.status

const isKnownStatus = (code: string): code is KnownStatus => code in viCommon.errors.status

const statusMessage = (status: number): string => {
  const code = String(status)
  return isKnownStatus(code)
    ? i18n.t(`common:errors.status.${code}`)
    : i18n.t('common:errors.otherStatus', { status })
}

const isUsable = (text: string | undefined): text is string => {
  const value = text?.trim()
  return Boolean(value) && !englishDefaultTitles.has(value as string) && !frameworkMessagePattern.test(value as string)
}

export const getFirstFieldError = (errors: Record<string, string[]> | undefined): string | undefined =>
  Object.values(errors ?? {}).flat().find((message) => isUsable(message))

export const getProblemMessage = (problem: ProblemLike | null | undefined, status: number): string => {
  if (isUsable(problem?.detail)) return problem.detail.trim()
  const fieldError = getFirstFieldError(problem?.errors)
  if (fieldError) return fieldError.trim()
  if (isUsable(problem?.title)) return problem.title.trim()
  return statusMessage(status)
}
