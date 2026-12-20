import Box from '@mui/material/Box'
import ButtonBase from '@mui/material/ButtonBase'
import Paper from '@mui/material/Paper'
import Popper from '@mui/material/Popper'
import { useTranslation } from 'react-i18next'
import { UserAvatar } from '../../members/components/UserAvatar'
import type { useMentionPicker } from '../hooks/useMentionPicker'

// Danh sách thành viên hiện ngay dưới chữ @ đang gõ.
export const MentionList = ({ picker }: { picker: ReturnType<typeof useMentionPicker> }) => {
  const { t } = useTranslation('answers')
  const { members, activeIndex, choose, getRect } = picker
  if (!getRect || members.length === 0) return null

  return (
    // Cao hơn hộp thoại, vì ô soạn cũng nằm trong hộp thoại sửa câu trả lời.
    <Popper anchorEl={{ getBoundingClientRect: getRect }} open placement="bottom-start" sx={{ zIndex: 'tooltip' }}>
      <Paper aria-label={t('editor.mentionList')} elevation={6} role="listbox" sx={{ mt: 0.5, width: 260, maxWidth: 'calc(100vw - 32px)', py: 0.5 }}>
        {members.map((member, index) => (
          <ButtonBase
            aria-selected={index === activeIndex}
            key={member.id}
            onClick={() => choose(member)}
            // Giữ con trỏ ở trong ô soạn khi bấm chuột vào danh sách.
            onMouseDown={(event) => event.preventDefault()}
            role="option"
            sx={{
              display: 'flex',
              justifyContent: 'flex-start',
              gap: 1.25,
              width: '100%',
              px: 1.5,
              py: 1,
              textAlign: 'left',
              bgcolor: index === activeIndex ? 'var(--color-primary-soft)' : undefined,
              '&:hover': { bgcolor: 'var(--color-hover)' },
            }}
            tabIndex={-1}
          >
            <UserAvatar avatarUrl={member.avatarUrl} displayName={member.displayName} size="xs" />
            <Box component="span" sx={{ minWidth: 0, overflow: 'hidden', fontSize: '0.875rem', fontWeight: 600, textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
              {member.displayName}
            </Box>
          </ButtonBase>
        ))}
      </Paper>
    </Popper>
  )
}
