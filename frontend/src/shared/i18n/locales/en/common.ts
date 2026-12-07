import type { viCommon } from '../vi/common'

export const enCommon: typeof viCommon = {
  errors: {
    timeout: 'The server is taking too long to respond. Please try again in a few minutes.',
    network: 'Cannot connect to TechForum. Please try again.',
    unknown: 'Something went wrong.',
    uploadInvalid: 'The upload API returned invalid data.',
    uploadShape: 'The upload API returned data in an unexpected format.',
    otherStatus: 'The API returned error code {{status}}.',
    status: {
      '400': 'The data you sent is not valid. Please check it again.',
      '401': 'You need to sign in to do this.',
      '403': 'You do not have permission to do this.',
      '404': 'The content was not found.',
      '405': 'This action is not supported.',
      '409': 'The data has changed in the meantime. Please reload the page and try again.',
      '413': 'The data you sent is too large.',
      '415': 'The format of the data you sent is not supported.',
      '422': 'The data you sent is not valid. Please check it again.',
      '429': 'You are sending too many requests. Please try again later.',
      '500': 'A system error occurred. Please try again later.',
      '502': 'The server is not responding yet. Please try again later.',
      '503': 'The server is busy. Please try again later.',
      '504': 'The server is responding too slowly. Please try again later.',
    },
  },
  errorBoundary: {
    title: 'This page cannot be shown',
    description: 'The interface ran into an unexpected error. You can reload the page to try again.',
    reload: 'Reload page',
  },
  notFound: {
    title: 'Page not found',
    description: 'The link may be wrong, or the content has been deleted or is no longer public.',
    home: 'Back to home',
    search: 'Search content',
  },
  breadcrumbs: 'Breadcrumb',
  pager: {
    previous: 'Previous page',
    next: 'Next page',
    position: 'Page {{page}} of {{totalPages}}',
  },
  retry: 'Try again',
  confirm: {
    cancel: 'Cancel',
    deleting: 'Deleting…',
  },
  discard: {
    title: 'Discard what you typed?',
    description: 'What you have typed will not be saved.',
    keepTyping: 'Keep typing',
    discard: 'Discard',
  },
  time: {
    justNow: 'just now',
  },
  compact: {
    thousand: 'K',
    million: 'M',
  },
}
