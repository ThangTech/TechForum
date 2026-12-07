import IconButton from '@mui/material/IconButton'
import Tooltip from '@mui/material/Tooltip'
import { useQueryClient } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import { changeAppLanguage } from '../i18n/i18n'
import { toAppLanguage } from '../i18n/languages'

// Đổi qua lại tiếng Việt và tiếng Anh. Nút ghi ngôn ngữ sẽ chuyển sang (EN hoặc VI); nhãn viết bằng chính ngôn ngữ đó
// để người đọc ngôn ngữ kia nhận ra.
export const LanguageToggle = () => {
  const { t, i18n } = useTranslation('layout')
  const queryClient = useQueryClient()
  const nextLanguage = toAppLanguage(i18n.language) === 'vi' ? 'en' : 'vi'
  const label = t('language.switchTo', { lng: nextLanguage })

  const switchLanguage = async () => {
    await changeAppLanguage(nextLanguage)
    // Câu chữ do API trả về (thông báo, gợi ý, câu báo lỗi) theo ngôn ngữ, nên tải lại dữ liệu đang hiện.
    await queryClient.invalidateQueries()
  }

  return (
    <Tooltip arrow title={<span lang={nextLanguage}>{label}</span>}>
      <IconButton
        aria-label={label}
        data-testid="language-toggle"
        lang={nextLanguage}
        onClick={() => void switchLanguage()}
        sx={{
          width: 36,
          height: 36,
          color: 'text.secondary',
          fontSize: '0.75rem',
          fontWeight: 800,
          letterSpacing: '0.04em',
          '&:hover': { bgcolor: 'var(--color-hover)', color: 'primary.main' },
        }}
      >
        {nextLanguage.toUpperCase()}
      </IconButton>
    </Tooltip>
  )
}
