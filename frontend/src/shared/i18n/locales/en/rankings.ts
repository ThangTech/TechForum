import type { viRankings } from '../vi/rankings'

export const enRankings: typeof viRankings = {
  card: {
    loading: 'Loading the ranking…',
    updatedAt: 'Updated at {{time}}',
  },
  list: {
    rank: 'Rank ',
    heatTitle: 'Heat in the chosen time range',
    heatUnit: 'heat points',
    views_one: '{{value}} read',
    views_other: '{{value}} reads',
    answers_one: '{{value}} answer',
    answers_other: '{{value}} answers',
    reputation: '{{value}} reputation',
    followers_one: '{{value}} follower',
    followers_other: '{{value}} followers',
  },
  preview: {
    title: 'Top this week',
    empty: 'No standout posts this week yet.',
    more: 'See the rankings →',
  },
  rules: {
    title: 'How heat is counted',
    view: 'One read',
    answer: 'One answer or comment',
    upvote: 'One upvote',
    bookmark: 'One save',
    points_one: '{{count}} point',
    points_other: '{{count}} points',
    note: 'Only activity in the chosen time range counts. Authors get nothing for answering or saving their own posts, and each person counts as one read per day. An author\'s score is the total heat of their posts plus 10 points for each upvote on their answers.',
  },
  page: {
    breadcrumb: 'Rankings',
    eyebrow: 'Rankings',
    title: 'Community highlights',
    description: 'The most read, voted, saved and discussed posts, and the most influential authors.',
    periodLabel: 'Time range',
    categoryLabel: 'Category',
    allCategories: 'All',
    topicsTitle: 'Top posts',
    topicsEmpty: 'No posts had activity in this time range.',
    authorsTitle: 'Top authors',
    authorsEmpty: 'No authors had activity in this time range.',
  },
  errors: {
    ranking: 'The ranking data has an unexpected format.',
  },
}
