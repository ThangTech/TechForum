import { useTranslation } from 'react-i18next'
import { NotFoundPanel } from '../shared/components/NotFoundPanel'
import { PageShell } from '../shared/components/PageShell'
import { usePageMeta } from '../shared/hooks/usePageMeta'

// Địa chỉ không khớp trang nào: báo rõ thay vì lặng lẽ đưa về trang chủ.
export const NotFoundPage = () => {
  const { t } = useTranslation('layout')
  usePageMeta(t('notFoundPage.title'), t('notFoundPage.metaDescription'))
  return (
    <PageShell maxWidth={720}>
      <NotFoundPanel description={t('notFoundPage.description')} />
    </PageShell>
  )
}
