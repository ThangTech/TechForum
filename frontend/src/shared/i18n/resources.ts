import { enAnswers } from './locales/en/answers'
import { enAuth } from './locales/en/auth'
import { enCommon } from './locales/en/common'
import { enCreator } from './locales/en/creator'
import { enHome } from './locales/en/home'
import { enInteractions } from './locales/en/interactions'
import { enLayout } from './locales/en/layout'
import { enMembers } from './locales/en/members'
import { enNotifications } from './locales/en/notifications'
import { enRankings } from './locales/en/rankings'
import { enReports } from './locales/en/reports'
import { enTopics } from './locales/en/topics'
import { viAnswers } from './locales/vi/answers'
import { viAuth } from './locales/vi/auth'
import { viCommon } from './locales/vi/common'
import { viCreator } from './locales/vi/creator'
import { viHome } from './locales/vi/home'
import { viInteractions } from './locales/vi/interactions'
import { viLayout } from './locales/vi/layout'
import { viMembers } from './locales/vi/members'
import { viNotifications } from './locales/vi/notifications'
import { viRankings } from './locales/vi/rankings'
import { viReports } from './locales/vi/reports'
import { viTopics } from './locales/vi/topics'

// Mỗi namespace là câu chữ của một module. Bản tiếng Anh mang kiểu của bản tiếng Việt, nên thiếu câu là tsc báo lỗi.
// Khu quản trị không dịch: người vận hành là người Việt.
export const resources = {
  vi: {
    common: viCommon,
    layout: viLayout,
    home: viHome,
    topics: viTopics,
    answers: viAnswers,
    interactions: viInteractions,
    auth: viAuth,
    members: viMembers,
    reports: viReports,
    creator: viCreator,
    rankings: viRankings,
    notifications: viNotifications,
  },
  en: {
    common: enCommon,
    layout: enLayout,
    home: enHome,
    topics: enTopics,
    answers: enAnswers,
    interactions: enInteractions,
    auth: enAuth,
    members: enMembers,
    reports: enReports,
    creator: enCreator,
    rankings: enRankings,
    notifications: enNotifications,
  },
}
