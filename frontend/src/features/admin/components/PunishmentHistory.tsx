import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { useAccountPunishments } from '../hooks/accountQueries'
import { formatAdminDateTime, punishmentStatus } from '../utils/punishment'

// Các lần xử phạt trước, để quản trị viên chọn mức phạt phù hợp cho lần này.
export const PunishmentHistory = ({ userId }: { userId: string }) => {
  const { data } = useAccountPunishments(userId)
  if (!data || data.length === 0) return null

  return (
    <Box component="section" sx={{ mt: 3 }}>
      <Typography component="h3" sx={{ fontSize: '0.875rem', fontWeight: 700 }}>Lịch sử xử phạt ({data.length})</Typography>
      <Stack component="ul" spacing={1} sx={{ m: 0, mt: 1, p: 0, maxHeight: 180, overflowY: 'auto', listStyle: 'none' }}>
        {data.map((item) => (
          <Box component="li" key={item.id} sx={{ pl: 1.5, borderLeft: 2, borderColor: 'divider', fontSize: '0.75rem', lineHeight: 1.6 }}>
            <strong>{item.actionType === 'Mute' ? 'Cấm đăng bài' : 'Khóa tài khoản'}</strong> · {formatAdminDateTime(item.createdAtUtc)} · {punishmentStatus(item)}
            <Box sx={{ color: 'text.secondary', overflowWrap: 'break-word' }}>{item.reason} ({item.administratorName})</Box>
          </Box>
        ))}
      </Stack>
    </Box>
  )
}
