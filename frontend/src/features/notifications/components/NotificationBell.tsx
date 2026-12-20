import Badge from '@mui/material/Badge'
import IconButton from '@mui/material/IconButton'
import Popover from '@mui/material/Popover'
import { useTheme } from '@mui/material/styles'
import useMediaQuery from '@mui/material/useMediaQuery'
import * as m from 'motion/react-m'
import { useState, type MouseEvent } from 'react'
import { useTranslation } from 'react-i18next'
import { useNavigate } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { useNotificationBell } from '../hooks/useNotificationBell'
import { NotificationInbox } from './NotificationInbox'

// Chuông trên thanh đầu trang: lắc khi có thông báo mới. Máy tính mở hộp thư thả xuống, điện thoại mở trang thông báo.
export const NotificationBell = () => {
  const { t } = useTranslation('notifications')
  const navigate = useNavigate()
  const isPhone = useMediaQuery(useTheme().breakpoints.down('sm'))
  const { unreadCount, ringCount } = useNotificationBell()
  const [anchor, setAnchor] = useState<HTMLElement | null>(null)
  const close = () => setAnchor(null)

  const open = (event: MouseEvent<HTMLElement>) => {
    if (isPhone) navigate(appRoutes.notifications)
    else setAnchor(event.currentTarget)
  }

  return (
    <>
      <IconButton
        aria-haspopup={isPhone ? undefined : 'dialog'}
        aria-label={unreadCount > 0 ? t('bellUnread', { count: unreadCount }) : t('bell')}
        onClick={open}
        sx={{ color: 'text.primary', '&:hover': { color: 'primary.main', bgcolor: 'transparent' } }}
      >
        {/* Số chưa đọc đã có trong aria-label nên ẩn với trình đọc màn hình. */}
        <Badge badgeContent={unreadCount} color="error" max={99} slotProps={{ badge: { 'aria-hidden': true } }}>
          {/* Đổi key thì animation chạy lại từ đầu. */}
          <m.svg
            animate={ringCount > 0 ? { rotate: [0, -16, 14, -10, 6, 0] } : undefined}
            aria-hidden="true"
            fill="none"
            height="20"
            key={ringCount}
            style={{ originX: 0.5, originY: 0.1 }}
            transition={{ duration: 0.7 }}
            viewBox="0 0 24 24"
            width="20"
          >
            <path d="M18 8a6 6 0 0 0-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9Z" stroke="currentColor" strokeLinejoin="round" strokeWidth="1.7" />
            <path d="M10 21h4" stroke="currentColor" strokeLinecap="round" strokeWidth="1.7" />
          </m.svg>
        </Badge>
      </IconButton>
      <Popover
        anchorEl={anchor}
        anchorOrigin={{ horizontal: 'right', vertical: 'bottom' }}
        onClose={close}
        open={anchor !== null}
        slotProps={{ paper: { 'aria-label': t('title'), role: 'dialog', sx: { mt: 1 } } }}
        transformOrigin={{ horizontal: 'right', vertical: 'top' }}
      >
        <NotificationInbox onClose={close} />
      </Popover>
    </>
  )
}
