import { useState } from 'react'
import { useActiveHeading } from '../hooks/useActiveHeading'
import type { ReadingHeading } from '../utils/readingContent'
import { useTranslation } from 'react-i18next'

interface Props {
  headings: ReadingHeading[]
  // desktop: khung "Mục lục" trong cột phải, thu gọn được. mobile: mục lục gập ở đầu bài trên màn hẹp.
  variant: 'desktop' | 'mobile'
}

// Dòng của phần đang đọc mang aria-current="location", nên trình đọc màn hình cũng biết đang ở đâu.
const HeadingLinks = ({ headings }: { headings: ReadingHeading[] }) => {
  const { t } = useTranslation('topics')
  const { activeId, listRef } = useActiveHeading(headings.map((heading) => heading.id))

  return (
    <nav aria-label={t('toc.label')}>
      <ol className="reading-toc__links" ref={listRef}>
        {headings.map((heading) => (
          <li className={heading.level === 3 ? 'reading-toc__child' : undefined} data-heading-id={heading.id} key={heading.id}>
            <a aria-current={heading.id === activeId ? 'location' : undefined} href={`#${heading.id}`}>{heading.title}</a>
          </li>
        ))}
      </ol>
    </nav>
  )
}

export const ReadingTableOfContents = ({ headings, variant }: Props) => {
  const { t } = useTranslation('topics')
  const [isCollapsed, setIsCollapsed] = useState(false)
  if (headings.length === 0) return null

  if (variant === 'mobile') {
    return (
      <details className="reading-toc reading-toc--mobile">
        <summary>{t('toc.title')} <span>{t('toc.headings', { count: headings.length })}</span></summary>
        <HeadingLinks headings={headings} />
      </details>
    )
  }

  return (
    <section aria-labelledby="reading-toc-title" className="side-panel reading-toc">
      <div className="side-panel__header">
        <h2 className="side-panel__title" id="reading-toc-title">{t('toc.title')}</h2>
        <button aria-expanded={!isCollapsed} className="side-panel__toggle" onClick={() => setIsCollapsed((value) => !value)} type="button">
          {isCollapsed ? t('toc.expand') : t('toc.collapse')}
        </button>
      </div>
      {!isCollapsed && <HeadingLinks headings={headings} />}
    </section>
  )
}
