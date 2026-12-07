import Box from '@mui/material/Box'
import Typography from '@mui/material/Typography'
import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../app/appRoutes'
import { useAuth } from '../../features/auth/hooks/authState'
import { useCategories } from '../../features/catalog/hooks/categories'
import { useTags } from '../../features/catalog/hooks/tags'
import { BackToTopButton } from './BackToTopButton'
import { contactEmail, exploreLinks, getAccountLinks, takeFirst, toTopicList, type FooterLabelledLink, type FooterLink } from './footerLogic'

const linkSx = {
  color: 'var(--color-footer-muted)',
  fontSize: '0.9rem',
  textDecoration: 'none',
  '&:hover': { color: 'var(--color-on-footer)' },
  '&:focus-visible': { outlineColor: 'var(--color-footer-accent)', color: 'var(--color-on-footer)' },
} as const

const FooterColumn = ({ title, children }: { title: string; children: ReactNode }) => (
  <Box component="nav" aria-label={title}>
    <Typography
      component="h2"
      sx={{ mb: 2, color: 'var(--color-on-footer)', fontSize: '0.8125rem', fontWeight: 700, letterSpacing: '0.08em', textTransform: 'uppercase' }}
    >
      {title}
    </Typography>
    {children}
  </Box>
)

const LinkList = ({ links }: { links: FooterLabelledLink[] }) => (
  <Box component="ul" sx={{ display: 'grid', gap: 1.25, m: 0, p: 0, listStyle: 'none' }}>
    {links.map((link) => (
      <li key={link.to}><Box component={Link} sx={linkSx} to={link.to}>{link.label}</Box></li>
    ))}
  </Box>
)

// The footer: who we are, the main places of the site, the pages of the member, and the categories and tags
// that exist right now. A link with a "#id" takes the visitor to that part of the page (see ScrollManager).
export const SiteFooter = () => {
  const { t } = useTranslation('layout')
  const { user } = useAuth()
  const withLabels = (links: FooterLink[]): FooterLabelledLink[] =>
    links.map((link) => ({ label: t(`footer.links.${link.key}`), to: link.to }))
  const categories = takeFirst(useCategories().data, 8)
  const tags = takeFirst(useTags().data, 12)

  return (
    <>
      <Box component="footer" sx={{ mt: 6, bgcolor: 'var(--color-footer)', color: 'var(--color-on-footer)' }}>
        <div className="site-footer__inner">
          <Box
            sx={{
              display: 'grid',
              gridTemplateColumns: { xs: 'repeat(2, minmax(0, 1fr))', md: '1.5fr 1fr 1fr 1.4fr' },
              gap: { xs: '32px 20px', md: 6 },
              py: { xs: 5, md: 7 },
            }}
          >
            {/* On a phone the first and the last block take the whole width; the two link columns stand side by side. */}
            <Box sx={{ gridColumn: { xs: '1 / -1', md: 'auto' } }}>
              <Box
                aria-label={t('footer.homeLabel')}
                component={Link}
                sx={{ color: 'var(--color-on-footer)', fontFamily: 'var(--font-heading)', fontSize: '1.5rem', fontWeight: 750, letterSpacing: '-0.03em', textDecoration: 'none', '&:focus-visible': { outlineColor: 'var(--color-footer-accent)' } }}
                to={appRoutes.home}
              >
                Tech<Box component="span" sx={{ color: 'var(--color-footer-accent)' }}>Forum</Box>
              </Box>
              <Typography sx={{ mt: 1.5, color: 'var(--color-footer-muted)', fontSize: '0.9rem', lineHeight: 1.7, maxWidth: 360 }}>
                {t('footer.about')}
              </Typography>
              <Box
                aria-hidden="true"
                component="code"
                sx={{ display: 'inline-block', mt: 2, px: 1.5, py: 0.75, border: 1, borderColor: 'var(--color-footer-border)', borderRadius: '6px', color: 'var(--color-footer-accent)', fontFamily: 'var(--font-mono)', fontSize: '0.8125rem' }}
              >
                {t('footer.motto')}<span className="footer-cursor" />
              </Box>
            </Box>

            <FooterColumn title={t('footer.explore')}><LinkList links={withLabels(exploreLinks)} /></FooterColumn>

            <FooterColumn title={user ? t('footer.yours') : t('footer.join')}><LinkList links={withLabels(getAccountLinks(Boolean(user)))} /></FooterColumn>

            <Box sx={{ display: 'grid', gap: 3, alignContent: 'start', gridColumn: { xs: '1 / -1', md: 'auto' } }}>
              {categories.length > 0 && (
                <FooterColumn title={t('footer.categories')}>
                  <LinkList links={categories.map((category) => ({ label: category.name, to: toTopicList(appRoutes.articles, `categoryId=${category.id}`) }))} />
                </FooterColumn>
              )}
              {tags.length > 0 && (
                <FooterColumn title={t('footer.popularTags')}>
                  <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1 }}>
                    {tags.map((tag) => (
                      <Box
                        component={Link}
                        key={tag.id}
                        sx={{
                          px: 1.25,
                          py: 0.375,
                          border: 1,
                          borderColor: 'var(--color-footer-border)',
                          borderRadius: '999px',
                          color: 'var(--color-footer-muted)',
                          fontSize: '0.8125rem',
                          textDecoration: 'none',
                          '&:hover, &:focus-visible': { borderColor: 'var(--color-footer-accent)', color: 'var(--color-footer-accent)' },
                          '&:focus-visible': { outlineColor: 'var(--color-footer-accent)' },
                        }}
                        to={toTopicList(appRoutes.search, `tagId=${tag.id}`)}
                      >
                        #{tag.name}
                      </Box>
                    ))}
                  </Box>
                </FooterColumn>
              )}
            </Box>
          </Box>

          <Box
            sx={{
              display: 'flex',
              flexWrap: 'wrap',
              alignItems: 'center',
              gap: 2,
              py: 3,
              // Keeps the last link away from the round "back to top" button, which sits over the corner of the page.
              pr: 7,
              '@media (min-width: 1400px)': { pr: 0 },
              borderTop: 1,
              borderColor: 'var(--color-footer-border)',
              color: 'var(--color-footer-muted)',
              fontSize: '0.8125rem',
            }}
          >
            <span>{t('footer.copyright', { year: new Date().getFullYear() })}</span>
            <span>
              {t('footer.contact')}{' '}
              <Box component="a" href={`mailto:${contactEmail}`} sx={{ ...linkSx, fontSize: 'inherit' }}>{contactEmail}</Box>
            </span>
            <Box component={Link} sx={{ ...linkSx, fontSize: 'inherit' }} to={appRoutes.privacy}>{t('footer.privacy')}</Box>
            <Box component={Link} sx={{ ...linkSx, fontSize: 'inherit' }} to={appRoutes.terms}>{t('footer.terms')}</Box>
          </Box>
        </div>
      </Box>
      <BackToTopButton />
    </>
  )
}
