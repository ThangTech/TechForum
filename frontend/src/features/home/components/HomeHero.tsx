import { useTranslation } from 'react-i18next'

interface HomeHeroProps {
  title: string
  description: string
}

export const HomeHero = ({ title, description }: HomeHeroProps) => {
  const { t } = useTranslation('home')
  return (
    <section className="home-hero" aria-labelledby="page-title">
      <div className="home-hero__copy">
        <p className="eyebrow">{t('hero.eyebrow')}</p>
        <h1 id="page-title">{title}</h1>
        <p className="home-hero__description">{description}</p>
      </div>
    </section>
  )
}
