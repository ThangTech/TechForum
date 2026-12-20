import { AnimatePresence } from 'motion/react'
import * as m from 'motion/react-m'

const SLIDE_DISTANCE = 10

// Điểm bình chọn: số mới trượt lên khi bình chọn tốt, trượt xuống khi bình chọn chưa tốt.
export const VoteScore = ({ text, myVote }: { text: string; myVote: number }) => {
  const offset = myVote < 0 ? -SLIDE_DISTANCE : SLIDE_DISTANCE

  return (
    <AnimatePresence initial={false} mode="popLayout">
      <m.span animate={{ opacity: 1, y: 0 }} exit={{ opacity: 0, y: -offset }} initial={{ opacity: 0, y: offset }} key={text} style={{ display: 'inline-block' }} transition={{ duration: 0.2 }}>
        {text}
      </m.span>
    </AnimatePresence>
  )
}
