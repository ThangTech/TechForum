import { useTranslation } from 'react-i18next'

// Cách tính điểm, viết lại cho người đọc; phải khớp RankingRules ở backend.
export const RankingRules = () => {
  const { t } = useTranslation('rankings')
  return (
    <section aria-labelledby="ranking-rules-title" className="ranking-card ranking-rules">
      <h2 id="ranking-rules-title">{t('rules.title')}</h2>
      <ul>
        <li><span>{t('rules.view')}</span><strong>{t('rules.points', { count: 1 })}</strong></li>
        <li><span>{t('rules.answer')}</span><strong>{t('rules.points', { count: 5 })}</strong></li>
        <li><span>{t('rules.upvote')}</span><strong>{t('rules.points', { count: 10 })}</strong></li>
        <li><span>{t('rules.bookmark')}</span><strong>{t('rules.points', { count: 10 })}</strong></li>
      </ul>
      <p>
        {t('rules.note')}
      </p>
    </section>
  )
}
