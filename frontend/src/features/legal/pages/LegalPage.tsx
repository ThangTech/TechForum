import Box from '@mui/material/Box'
import MuiLink from '@mui/material/Link'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { PageHeading } from '../../../shared/components/PageHeading'
import { PageShell } from '../../../shared/components/PageShell'
import { usePageMeta } from '../../../shared/hooks/usePageMeta'
import { useTranslation } from 'react-i18next'
import { formatDate } from '../../../shared/i18n/format'
import { privacyPolicy, termsOfUse } from '../content/legalContent'
import { privacyPolicyEn, termsOfUseEn } from '../content/legalContentEn'

const documents = {
  vi: { privacy: privacyPolicy, terms: termsOfUse },
  en: { privacy: privacyPolicyEn, terms: termsOfUseEn },
}

// Trang Chính sách bảo mật và Điều khoản sử dụng: cùng một khung, chỉ khác nội dung.
// Văn bản dài nên để nguyên trong file nội dung theo từng ngôn ngữ, không đưa vào từ điển.
export const LegalPage = ({ kind }: { kind: 'privacy' | 'terms' }) => {
  const { t, i18n } = useTranslation('layout')
  const document = documents[i18n.language === 'en' ? 'en' : 'vi'][kind]
  const other = kind === 'privacy'
    ? { label: t('footer.terms'), to: appRoutes.terms }
    : { label: t('footer.privacy'), to: appRoutes.privacy }
  const updatedOn = formatDate(`${document.updatedOn}T00:00:00`, { day: '2-digit', month: '2-digit', year: 'numeric' })
  usePageMeta(document.title, document.description)

  return (
    <PageShell maxWidth={760}>
      <PageHeading description={document.description} eyebrow={t('legal.updatedOn', { date: updatedOn })} title={document.title} />
      <Box className="reading-content" component="article" sx={{ mt: 4, color: 'text.primary', lineHeight: 1.75 }}>
        {document.sections.map((section) => (
          <Box component="section" key={section.heading} sx={{ mt: 4 }}>
            <Typography component="h2" sx={{ mb: 1.5, color: 'var(--color-heading)', fontSize: '1.2rem', fontWeight: 700 }}>
              {section.heading}
            </Typography>
            {section.paragraphs?.map((paragraph) => <p key={paragraph}>{paragraph}</p>)}
            {section.items && (
              <Box component="ul" sx={{ pl: 3, display: 'grid', gap: 1, listStyle: 'disc' }}>
                {section.items.map((item) => <li key={item}>{item}</li>)}
              </Box>
            )}
          </Box>
        ))}
        <Typography sx={{ mt: 5, color: 'text.secondary' }}>
          {t('legal.seeAlso')} <MuiLink component={Link} to={other.to} underline="always">{other.label}</MuiLink>
        </Typography>
      </Box>
    </PageShell>
  )
}
