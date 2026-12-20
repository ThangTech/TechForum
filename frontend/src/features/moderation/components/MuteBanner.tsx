import Alert from '@mui/material/Alert'
import { useTranslation } from 'react-i18next'
import { formatDateTime } from '../../../shared/i18n/format'
import { useMyMute } from '../hooks/myMute'

// Thanh báo đầu trang cho thành viên đang bị cấm đăng bài: cấm đến khi nào và vì sao.
export const MuteBanner = () => {
  const { t } = useTranslation('layout')
  const { data: mute } = useMyMute()
  if (!mute) return null

  return (
    <Alert severity="error" role="status" sx={{ borderRadius: 0 }}>
      {mute.expiresAtUtc
        ? t('muteBanner.until', { date: formatDateTime(mute.expiresAtUtc), reason: mute.reason })
        : t('muteBanner.forever', { reason: mute.reason })}
    </Alert>
  )
}
