import type { viInteractions } from '../vi/interactions'

export const enInteractions: typeof viInteractions = {
  vote: {
    up: 'Upvote',
    upOff: 'Remove upvote',
    down: 'Downvote',
    downOff: 'Remove downvote',
    labelFor: '{{label}} ({{subject}})',
    groupFor: 'Vote on the {{subject}}',
    topicSubject: 'post',
    downHint: '{{label}}. It costs you 1 reputation point (returned when you take the vote back). Needs an account at least 7 days old or at least 50 reputation.',
    scoreHidden: 'The score is hidden for the first 2 hours after posting so people can judge fairly',
    score: 'Score: {{score}}',
    new: 'New',
    ownTopic: 'You cannot vote on your own post',
    error: 'Could not vote right now.',
  },
  bookmark: {
    save: 'Save post',
    unsave: 'Remove from saved',
    saved: 'Post saved. Find it again under Saved.',
    removed: 'Removed from saved.',
    error: 'Could not update your saved posts.',
    countError: 'Could not load the save count. Click to try again.',
  },
  rail: {
    assistant: 'Ask the AI assistant',
    label: 'Post actions',
    discussion: 'Go to the discussion',
    share: 'Share',
    report: 'Report post',
  },
  share: {
    copied: 'Link to the post copied.',
    error: 'Could not share or copy the link.',
  },
  saved: {
    title: 'Saved content',
    eyebrow: 'Personal library',
    description: 'Articles and questions you want to read again.',
    dateLabel: 'Saved',
    emptyTitle: 'You have not saved anything yet',
    loadError: 'Could not load your saved list.',
    loading: 'Loading saved content…',
    pagination: 'Saved content pages',
  },
  errors: {
    bookmark: 'The saved-post data from the API has an unexpected format.',
    savedList: 'The saved list from the API has an unexpected format.',
    vote: 'The vote data from the API has an unexpected format.',
  },
}
