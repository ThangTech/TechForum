import { useState } from 'react'
import type { ReadingHeading } from '../utils/readingContent'

interface Props {
  headings: ReadingHeading[]
  // desktop: khung "Mục lục" trong cột phải, thu gọn được. mobile: mục lục gập ở đầu bài trên màn hẹp.
  variant: 'desktop' | 'mobile'
}

const HeadingLinks = ({ headings }: { headings: ReadingHeading[] }) => (
  <nav aria-label="Mục lục nội dung">
    <ol className="reading-toc__links">
      {headings.map((heading) => (
        <li className={heading.level === 3 ? 'reading-toc__child' : undefined} key={heading.id}>
          <a href={`#${heading.id}`}>{heading.title}</a>
        </li>
      ))}
    </ol>
  </nav>
)

export const ReadingTableOfContents = ({ headings, variant }: Props) => {
  const [isCollapsed, setIsCollapsed] = useState(false)
  if (headings.length === 0) return null

  if (variant === 'mobile') {
    return (
      <details className="reading-toc reading-toc--mobile">
        <summary>Mục lục <span>({headings.length} đề mục)</span></summary>
        <HeadingLinks headings={headings} />
      </details>
    )
  }

  return (
    <section aria-labelledby="reading-toc-title" className="side-panel reading-toc">
      <div className="side-panel__header">
        <h2 className="side-panel__title" id="reading-toc-title">Mục lục</h2>
        <button aria-expanded={!isCollapsed} className="side-panel__toggle" onClick={() => setIsCollapsed((value) => !value)} type="button">
          {isCollapsed ? 'Mở rộng' : 'Thu gọn'}
        </button>
      </div>
      {!isCollapsed && <HeadingLinks headings={headings} />}
    </section>
  )
}
