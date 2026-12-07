import i18n from '../../../shared/i18n/i18n'
import type { TopicFeedMode, TopicRange } from '../../topics/types/topics'

// The tabs of the news feed, in order. The word on each tab comes from the dictionary (home:feeds).
export const feedTabs = ['latest', 'hot', 'top', 'weekly', 'following'] as const satisfies readonly TopicFeedMode[]

// The times of the tab "Top" (home:ranges).
export const topRanges = ['day', 'week', 'month', 'all'] as const satisfies readonly TopicRange[]

export const feedLabel = (feed: TopicFeedMode): string => i18n.t(`home:feeds.${feed}`)

export const rangeLabel = (range: TopicRange): string => i18n.t(`home:ranges.${range}`)

export const defaultTopRange: TopicRange = 'week'

// The tab that the address (?feed=) asks for; anything that is not a tab gives "latest".
export const parseFeed = (value: string | null): TopicFeedMode =>
  feedTabs.some((feed) => feed === value) ? (value as TopicFeedMode) : 'latest'

export const parseRange = (value: string | null): TopicRange =>
  topRanges.some((range) => range === value) ? (value as TopicRange) : defaultTopRange

// The "sort" that the API is asked for. "weekly", "hot" and "top" are sorts of the API; "latest" and "following" are not.
export const getFeedSort = (feed: TopicFeedMode, fixedSort?: 'discussion'): 'discussion' | 'weekly' | 'hot' | 'top' | undefined =>
  feed === 'weekly' || feed === 'hot' || feed === 'top' ? feed : fixedSort

// The score is shown on the cards of the tabs that order by it.
export const showsScore = (feed: TopicFeedMode): boolean => feed === 'hot' || feed === 'top'

// The sentence under the tabs, so a visitor knows how the list is ordered.
export const describeFeed = (feed: TopicFeedMode, range: TopicRange): string => {
  switch (feed) {
    case 'weekly':
      return i18n.t('home:feedDescriptions.weekly')
    case 'following':
      return i18n.t('home:feedDescriptions.following')
    case 'hot':
      return i18n.t('home:feedDescriptions.hot')
    case 'top':
      return i18n.t('home:feedDescriptions.top', { range: rangeLabel(range).toLowerCase() })
    default:
      return i18n.t('home:feedDescriptions.latest')
  }
}
