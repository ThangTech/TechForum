import { useId } from 'react'
import type { AppLanguage } from '../i18n/languages'

interface LanguageFlagProps {
  language: AppLanguage
  size?: number
}

// Cờ vẽ bằng SVG thay cho emoji 🇻🇳 🇬🇧: Windows không hiện emoji cờ mà chỉ hiện hai chữ "VN", "GB".
// Chỉ để trang trí; tên ngôn ngữ luôn được ghi bằng chữ bên cạnh.
export const LanguageFlag = ({ language, size = 20 }: LanguageFlagProps) => {
  // Menu vẽ nhiều cờ Anh cùng lúc, nên clipPath cần mã riêng cho từng lá cờ.
  const clipId = useId()
  const height = Math.round((size * 2) / 3)
  const frame = { width: size, height, 'aria-hidden': true, focusable: false, className: 'language-flag' } as const

  if (language === 'vi') {
    return (
      <svg {...frame} viewBox="0 0 30 20">
        <rect fill="#DA251D" height="20" width="30" />
        <polygon
          fill="#FFFF00"
          points="15,4.4 16.35,8.55 20.71,8.55 17.18,11.11 18.53,15.25 15,12.69 11.47,15.25 12.82,11.11 9.29,8.55 13.65,8.55"
        />
      </svg>
    )
  }

  // Cờ Liên hiệp Anh, cắt vào khung 3:2 cho cùng cỡ với cờ Việt Nam.
  return (
    <svg {...frame} preserveAspectRatio="xMidYMid slice" viewBox="0 0 60 30">
      <clipPath id={`${clipId}-diagonal`}>
        <path d="M30,15 h30 v15 z v15 h-30 z h-30 v-15 z v-15 h30 z" />
      </clipPath>
      <rect fill="#012169" height="30" width="60" />
      <path d="M0,0 L60,30 M60,0 L0,30" stroke="#FFFFFF" strokeWidth="6" />
      <path clipPath={`url(#${clipId}-diagonal)`} d="M0,0 L60,30 M60,0 L0,30" stroke="#C8102E" strokeWidth="4" />
      <path d="M30,0 v30 M0,15 h60" stroke="#FFFFFF" strokeWidth="10" />
      <path d="M30,0 v30 M0,15 h60" stroke="#C8102E" strokeWidth="6" />
    </svg>
  )
}
