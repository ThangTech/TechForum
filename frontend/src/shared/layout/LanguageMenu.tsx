import Button from '@mui/material/Button'
import ListItemIcon from '@mui/material/ListItemIcon'
import ListItemText from '@mui/material/ListItemText'
import Menu from '@mui/material/Menu'
import MenuItem from '@mui/material/MenuItem'
import { useQueryClient } from '@tanstack/react-query'
import { useId, useState, type MouseEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { changeAppLanguage } from '../i18n/i18n'
import { appLanguages, languageNames, toAppLanguage, type AppLanguage } from '../i18n/languages'
import { LanguageFlag } from './LanguageFlag'

// Chọn ngôn ngữ trên header: nút hiện cờ và mã của ngôn ngữ đang dùng, menu liệt kê từng ngôn ngữ kèm cờ.
// Tên ngôn ngữ viết bằng chính ngôn ngữ đó ("Tiếng Việt", "English") để người đọc ngôn ngữ kia vẫn nhận ra.
export const LanguageMenu = () => {
  const { t, i18n } = useTranslation('layout')
  const queryClient = useQueryClient()
  const menuId = useId()
  const [anchor, setAnchor] = useState<HTMLElement | null>(null)
  const current = toAppLanguage(i18n.language)
  const label = t('language.current', { name: languageNames[current] })

  const choose = async (language: AppLanguage) => {
    setAnchor(null)
    if (language === current) return
    await changeAppLanguage(language)
    // Câu chữ do API trả về (thông báo, gợi ý, câu báo lỗi) theo ngôn ngữ, nên tải lại dữ liệu đang hiện.
    await queryClient.invalidateQueries()
  }

  return (
    <>
      <Button
        aria-controls={anchor ? menuId : undefined}
        aria-expanded={anchor ? 'true' : undefined}
        aria-haspopup="menu"
        aria-label={label}
        data-testid="language-menu"
        onClick={(event: MouseEvent<HTMLElement>) => setAnchor(event.currentTarget)}
        size="small"
        sx={{
          minWidth: 0,
          height: 36,
          px: { xs: 0.75, sm: 1 },
          gap: 0.75,
          color: 'text.secondary',
          fontSize: '0.75rem',
          fontWeight: 800,
          letterSpacing: '0.04em',
          '&:hover': { bgcolor: 'var(--color-hover)', color: 'primary.main' },
          // Điện thoại hẹp chỉ hiện cờ, để nút giao diện sáng/tối không bị đẩy xuống dòng dưới.
          '& .language-menu__code': { display: { xs: 'none', sm: 'inline' } },
        }}
      >
        <LanguageFlag language={current} />
        <span aria-hidden="true" className="language-menu__code">{current.toUpperCase()}</span>
        <svg aria-hidden="true" fill="currentColor" height="10" viewBox="0 0 10 10" width="10">
          <path d="M1.5 3.5 5 7l3.5-3.5" fill="none" stroke="currentColor" strokeLinecap="round" strokeWidth="1.5" />
        </svg>
      </Button>
      <Menu
        anchorEl={anchor}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
        id={menuId}
        onClose={() => setAnchor(null)}
        open={Boolean(anchor)}
        transformOrigin={{ vertical: 'top', horizontal: 'right' }}
      >
        {appLanguages.map((language) => (
          <MenuItem
            key={language}
            lang={language}
            aria-checked={language === current}
            onClick={() => void choose(language)}
            role="menuitemradio"
            selected={language === current}
            sx={{ minWidth: 168 }}
          >
            <ListItemIcon sx={{ minWidth: 32 }}>
              <LanguageFlag language={language} size={22} />
            </ListItemIcon>
            <ListItemText>{languageNames[language]}</ListItemText>
            {language === current && (
              <svg aria-hidden="true" height="16" viewBox="0 0 16 16" width="16">
                <path d="m3 8.5 3.2 3L13 4.5" fill="none" stroke="currentColor" strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" />
              </svg>
            )}
          </MenuItem>
        ))}
      </Menu>
    </>
  )
}
