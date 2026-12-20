import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Stack from '@mui/material/Stack'
import Tab from '@mui/material/Tab'
import Tabs from '@mui/material/Tabs'
import Typography from '@mui/material/Typography'
import { AnimatePresence } from 'motion/react'
import * as m from 'motion/react-m'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { useNotificationInbox } from '../hooks/useNotificationInbox'
import { NotificationRow } from './NotificationRow'

export const NotificationInbox = ({ onClose }: { onClose: () => void }) => {
  const { t } = useTranslation(['notifications', 'common'])
  const inbox = useNotificationInbox(onClose)
  const emptyText = inbox.unreadOnly ? t('emptyUnread') : t('empty')

  return (
    <Box sx={{ width: 380, maxWidth: '100%' }}>
      <Stack direction="row" sx={{ alignItems: 'center', justifyContent: 'space-between', px: 2.5, pt: 2 }}>
        <Typography component="h2" sx={{ color: 'var(--color-heading)', fontSize: '1rem', fontWeight: 700 }}>{t('title')}</Typography>
        <Button disabled={inbox.unreadCount === 0} loading={inbox.isMarkingAll} onClick={inbox.markAllRead} size="small">{t('markAllRead')}</Button>
      </Stack>
      <Tabs aria-label={t('title')} onChange={(_, value: string) => inbox.setUnreadOnly(value === 'unread')} sx={{ px: 1.5, borderBottom: 1, borderColor: 'divider' }} value={inbox.unreadOnly ? 'unread' : 'all'}>
        <Tab label={t('tabs.all')} value="all" />
        <Tab label={t('tabs.unread', { count: inbox.unreadCount })} value="unread" />
      </Tabs>

      <Box component="ul" sx={{ m: 0, p: 0, maxHeight: 400, overflowY: 'auto', listStyle: 'none', '& > li + li': { borderTop: 1, borderColor: 'divider' } }}>
        {/* Thông báo mới trượt vào đầu danh sách, các dòng cũ dồn xuống; thông báo được gộp thêm người thì chạy lên đầu. */}
        <AnimatePresence initial={false} mode="popLayout">
          {inbox.items.map((item) => (
            <m.li animate={{ opacity: 1, y: 0 }} exit={{ opacity: 0 }} initial={{ opacity: 0, y: -24 }} key={item.id} layout="position" transition={{ duration: 0.25 }}>
              <NotificationRow item={item} onOpen={() => inbox.open(item)} />
            </m.li>
          ))}
        </AnimatePresence>
      </Box>
      {inbox.items.length === 0 && (
        <Box role="status" sx={{ px: 2.5, py: 5, textAlign: 'center' }}>
          <Typography color={inbox.error ? 'error' : 'text.secondary'} variant="body2">{inbox.isLoading ? t('loading') : inbox.error ?? emptyText}</Typography>
          {inbox.error && <Button onClick={inbox.retry} size="small" sx={{ mt: 1 }}>{t('common:retry')}</Button>}
        </Box>
      )}

      <Box sx={{ p: 1, borderTop: 1, borderColor: 'divider' }}>
        <Button component={Link} fullWidth onClick={onClose} to={appRoutes.notifications}>{t('viewAll')}</Button>
      </Box>
    </Box>
  )
}
