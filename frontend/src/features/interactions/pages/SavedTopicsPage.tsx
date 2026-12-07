import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { PersonalTopicList } from '../../topics/components/PersonalTopicList'
import { useSavedTopicsPage } from '../hooks/useSavedTopicsPage'
import { useTranslation } from 'react-i18next'

export const SavedTopicsPage = () => {
  const { t } = useTranslation('interactions')
  const { page, savedQuery, changePage } = useSavedTopicsPage()

  return (
    <PageShell maxWidth={1240}>
      <PageHeading description={t('saved.description')} eyebrow={t('saved.eyebrow')} title={t('saved.title')} />
      <PersonalTopicList
        dateLabel={t('saved.dateLabel')}
        emptyTitle={t('saved.emptyTitle')}
        errorText={t('saved.loadError')}
        loadingText={t('saved.loading')}
        onPageChange={changePage}
        page={page}
        pagerLabel={t('saved.pagination')}
        query={savedQuery}
      />
    </PageShell>
  )
}
