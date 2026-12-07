import i18n from '../i18n/i18n'

// The text shown to the user for a failed query. API errors already have a message in the chosen language.
export const getErrorMessage = (
  error: unknown,
  fallback?: string,
): string | null => {
  if (error === null || error === undefined) {
    return null
  }

  return error instanceof Error && error.message ? error.message : fallback ?? i18n.t('errors.unknown')
}
