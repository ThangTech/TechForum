import { LazyMotion, MotionConfig } from 'motion/react'
import type { ReactNode } from 'react'

const loadFeatures = () => import('./motionFeatures').then((module) => module.default)

// Dùng m.div, m.li... (motion/react-m) trong component, không dùng motion.div, để trang tải nhẹ hơn.
// reducedMotion="user": máy bật "giảm chuyển động" thì không chạy hiệu ứng di chuyển.
export const MotionProvider = ({ children }: { children: ReactNode }) => (
  <LazyMotion features={loadFeatures} strict>
    <MotionConfig reducedMotion="user">{children}</MotionConfig>
  </LazyMotion>
)
