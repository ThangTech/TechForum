import { appRoutes } from '../../app/appRoutes'
import type { viLayout } from '../i18n/locales/vi/layout'

// key là tên câu trong từ điển layout (footer.links.*), nên chữ hiện theo ngôn ngữ đang chọn.
export interface FooterLink {
  key: keyof typeof viLayout.footer.links
  to: string
}

export interface FooterLabelledLink {
  label: string
  to: string
}

// The links of the "Khám phá" column. They are the same for everybody.
// Hộp thư liên hệ của trang (hộp thư thật trên tên miền techforum.id.vn).
export const contactEmail = 'contact@techforum.id.vn'

export const exploreLinks: FooterLink[] = [
  { key: 'articles', to: appRoutes.articles },
  { key: 'questions', to: appRoutes.questions },
  { key: 'discussions', to: appRoutes.discussions },
  { key: 'communities', to: appRoutes.communities },
  // Not a page: it takes the visitor to the search box in the header, wherever they are (the id is in HeaderSearch).
  { key: 'search', to: '#header-search' },
  // Opens the home page and starts its short guide, for a guest and for a member.
  { key: 'guide', to: appRoutes.homeTour },
]

// The "Của bạn" column: a member gets the pages of their own, a guest gets the way in.
export const getAccountLinks = (isSignedIn: boolean): FooterLink[] =>
  isSignedIn
    ? [
        { key: 'write', to: appRoutes.write },
        { key: 'myTopics', to: appRoutes.myTopics },
        { key: 'saved', to: appRoutes.saved },
        { key: 'activity', to: appRoutes.activity },
        { key: 'notifications', to: appRoutes.notifications },
        { key: 'myReports', to: appRoutes.myReports },
      ]
    : [
        { key: 'signIn', to: appRoutes.login },
        { key: 'register', to: appRoutes.register },
        { key: 'forgotPassword', to: appRoutes.forgotPassword },
      ]

// A link to the list of a page: the list has the id "topic-list", so the page opens at the list and not at its title.
export const toTopicList = (path: string, search: string): string => `${path}?${search}#topic-list`

// Shows the first few items of a long list so that the footer does not grow with the data.
export const takeFirst = <T>(items: readonly T[] | undefined, count: number): T[] => (items ?? []).slice(0, count)
