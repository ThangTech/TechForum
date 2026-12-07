import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { NavLink } from 'react-router-dom'
import { useAuth } from '../../auth/hooks/authState'
import { appRoutes } from '../../../app/appRoutes'
import type { viHome } from '../../../shared/i18n/locales/vi/home'
import {
  ActivityIcon,
  ArticleIcon,
  CommunityIcon,
  CreatorIcon,
  DiscussionIcon,
  MyTopicsIcon,
  QuestionIcon,
  RankingIcon,
  StarNavIcon,
} from '../../../shared/components/NavIcons'

type ExploreKey = Exclude<keyof typeof viHome.explore, 'label' | 'title' | 'yours'>

interface ExploreLink {
  to: string
  // Tên câu trong từ điển home (explore.*).
  key: ExploreKey
  icon: ReactNode
  // Trang chủ và /articles cùng hiển thị danh sách bài viết nên cùng được đánh dấu đang chọn.
  alsoActiveOn?: string
}

const exploreLinks: ExploreLink[] = [
  { to: appRoutes.articles, key: 'articles', icon: <ArticleIcon />, alsoActiveOn: appRoutes.home },
  { to: appRoutes.questions, key: 'questions', icon: <QuestionIcon /> },
  { to: appRoutes.discussions, key: 'discussions', icon: <DiscussionIcon /> },
  { to: appRoutes.communities, key: 'communities', icon: <CommunityIcon /> },
  { to: appRoutes.rankings, key: 'rankings', icon: <RankingIcon /> },
]

const memberLinks: ExploreLink[] = [
  { to: appRoutes.saved, key: 'saved', icon: <StarNavIcon /> },
  { to: appRoutes.activity, key: 'activity', icon: <ActivityIcon /> },
  { to: appRoutes.myTopics, key: 'myTopics', icon: <MyTopicsIcon /> },
  { to: appRoutes.creator, key: 'creator', icon: <CreatorIcon /> },
]

const renderLinks = (links: ExploreLink[], currentPath: string, labelOf: (key: ExploreKey) => string) => links.map((link) => {
  const isCurrent = currentPath === link.to || currentPath === link.alsoActiveOn
  return (
    <li key={link.to}>
      <NavLink
        aria-current={isCurrent ? 'page' : undefined}
        className={`explore-nav__link${isCurrent ? ' explore-nav__link--active' : ''}`}
        end
        to={link.to}
      >
        {link.icon}
        <span>{labelOf(link.key)}</span>
      </NavLink>
    </li>
  )
})

interface ExploreNavProps {
  currentPath: string
}

export const ExploreNav = ({ currentPath }: ExploreNavProps) => {
  const { t } = useTranslation('home')
  const { user } = useAuth()
  const labelOf = (key: ExploreKey) => t(`explore.${key}`)

  return (
    <nav aria-label={t('explore.label')} className="explore-nav">
      <h2 className="sr-only">{t('explore.title')}</h2>
      <ul>{renderLinks(exploreLinks, currentPath, labelOf)}</ul>
      {user && (
        <>
          <h2 className="explore-nav__title explore-nav__title--second">{t('explore.yours')}</h2>
          <ul>{renderLinks(memberLinks, currentPath, labelOf)}</ul>
        </>
      )}
    </nav>
  )
}
