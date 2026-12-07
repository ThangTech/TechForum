import 'i18next'
import type { resources } from './resources'

// Khóa dịch được kiểm tra khi build: gõ sai khóa hoặc thiếu câu là tsc báo lỗi.
declare module 'i18next' {
  interface CustomTypeOptions {
    defaultNS: 'common'
    resources: (typeof resources)['vi']
  }
}
