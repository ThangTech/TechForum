import type { TopicType } from '../types/topics'
import { useTranslation } from 'react-i18next'

// Khung gợi ý ở cột phải, học từ trang đặt câu hỏi của SegmentFault.
export const WritingTips = ({ type }: { type: TopicType }) => {
  const { t } = useTranslation('topics')
  const tips = { title: t(`tips.${type}.title`), items: t(`tips.${type}.items`, { returnObjects: true }) }

  return (
    <aside aria-label={tips.title} className="writing-tips">
      <h2>{tips.title}</h2>
      <ul>
        {tips.items.map((item) => <li key={item}>{item}</li>)}
      </ul>
    </aside>
  )
}
