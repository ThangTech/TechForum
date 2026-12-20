import * as m from 'motion/react-m'
import type { VoteDirection } from '../utils/voteLogic'

interface VoteArrowProps {
  direction: VoteDirection
  size: number
  isOn: boolean
}

// Mũi tên ▲ ▼: nảy lên một nhịp khi được chọn. initial={false} để mở trang không chạy hiệu ứng.
export const VoteArrow = ({ direction, size, isOn }: VoteArrowProps) => (
  <m.svg animate={{ scale: isOn ? [1, 1.4, 1] : 1 }} aria-hidden="true" fill="currentColor" height={size} initial={false} transition={{ duration: 0.3 }} viewBox="0 0 24 24" width={size}>
    <path d={direction === 1 ? 'M12 5 3 17h18z' : 'M12 19 21 7H3z'} />
  </m.svg>
)
