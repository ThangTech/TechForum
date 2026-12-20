import Box from '@mui/material/Box'
import ButtonBase from '@mui/material/ButtonBase'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import { CheckCircleIcon, CommentActionIcon, FlagIcon, ReplyIcon, StarActionIcon, ThumbUpIcon } from '../../../shared/components/ActionIcons'
import { formatShortDateTime } from '../../../shared/i18n/format'
import type { NotificationItem } from '../types/notifications'

const iconByType: Record<string, typeof FlagIcon> = {
  'new-answer': CommentActionIcon,
  'accepted-answer': CheckCircleIcon,
  'new-follower': StarActionIcon,
  upvote: ThumbUpIcon,
  mention: ReplyIcon,
}

interface NotificationRowProps {
  item: NotificationItem
  isBusy?: boolean
  onOpen: () => void
}

// Một dòng thông báo, dùng ở trang thông báo và hộp thư trên thanh đầu trang.
export const NotificationRow = ({ item, isBusy = false, onOpen }: NotificationRowProps) => {
  const { t } = useTranslation('notifications')
  // Các loại còn lại đều do quản trị viên hoặc hệ thống kiểm duyệt gửi.
  const TypeIcon = iconByType[item.type] ?? FlagIcon

  return (
    <ButtonBase
      disabled={isBusy}
      onClick={onOpen}
      sx={{
        display: 'flex',
        alignItems: 'flex-start',
        justifyContent: 'flex-start',
        gap: 1.5,
        width: '100%',
        px: 2.5,
        py: 2,
        textAlign: 'left',
        bgcolor: item.readAtUtc ? undefined : 'var(--color-primary-soft)',
        '&:hover': { bgcolor: 'var(--color-hover)' },
        '&.Mui-disabled': { opacity: 0.6 },
      }}
    >
      <Box component="span" sx={{ display: 'grid', flexShrink: 0, placeItems: 'center', width: 36, height: 36, borderRadius: '50%', bgcolor: 'primary.light', color: 'primary.dark' }}>
        <TypeIcon />
      </Box>
      <Box component="span" sx={{ minWidth: 0, flex: 1 }}>
        <Typography component="strong" sx={{ display: 'block', color: 'var(--color-heading)', fontSize: '0.875rem', fontWeight: 700 }}>{item.title}</Typography>
        <Typography color="text.secondary" component="span" sx={{ display: 'block', mt: 0.25, lineHeight: '1.4rem', whiteSpace: 'pre-wrap', overflowWrap: 'anywhere' }} variant="body2">{item.message}</Typography>
        <Typography color="text.secondary" component="time" dateTime={item.createdAtUtc} sx={{ display: 'block', mt: 0.75, fontSize: '0.75rem' }}>
          {formatShortDateTime(item.createdAtUtc)}
        </Typography>
      </Box>
      {!item.readAtUtc && <Box aria-label={t('unreadDot')} component="span" role="img" sx={{ mt: 0.75, width: 10, height: 10, flexShrink: 0, borderRadius: '50%', bgcolor: 'primary.main' }} />}
    </ButtonBase>
  )
}
