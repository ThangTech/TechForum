import { Link } from 'react-router-dom'
import type { AdminAccount, PunishmentKind } from '../types/adminAccounts'
import { appRoutes } from '../../../app/appRoutes'
import { formatExpiry } from '../utils/punishment'
import { StatusBadge } from './StatusBadge'
import Box from '@mui/material/Box'
import TableCell from '@mui/material/TableCell'
import Typography from '@mui/material/Typography'
import TableRow from '@mui/material/TableRow'

const PunishmentDetail = ({ expiresAtUtc, reason }: { expiresAtUtc: string | null; reason: string | null }) => (
  <>
    <span className="admin-table-secondary">{formatExpiry(expiresAtUtc)}</span>
    {reason && <Typography sx={{ mt: 0.5, maxWidth: 256, overflowWrap: 'break-word', fontSize: '0.75rem' }}>{reason}</Typography>}
  </>
)

export const AccountAdminCard = ({
  account,
  busyId,
  currentUserId,
  onPunish,
  onChangeRole,
}: {
  account: AdminAccount
  busyId: string | null
  currentUserId: string | null
  onPunish: (account: AdminAccount, kind: PunishmentKind) => void
  onChangeRole: (account: AdminAccount) => void
}) => (
  <TableRow>
    <TableCell>
      <Link className="admin-table-primary" to={appRoutes.member(account.id)}>
        {account.displayName}
      </Link>
      <span className="admin-table-secondary">{account.email}</span>
      {!account.emailConfirmed && <StatusBadge tone="amber">Chưa xác minh email</StatusBadge>}
    </TableCell>
    <TableCell sx={{ whiteSpace: 'nowrap' }}>
      {account.topicCount} bài · {account.answerCount} trả lời
      {account.violationCount > 0 && (
        <span className="admin-table-secondary" style={{ color: 'var(--color-danger, #b91c1c)' }}>
          {account.violationCount} lần vi phạm
        </span>
      )}
    </TableCell>
    <TableCell>
      <StatusBadge tone={account.isAdministrator ? 'blue' : 'neutral'}>
        {account.isAdministrator ? 'Quản trị viên' : 'Thành viên'}
      </StatusBadge>
    </TableCell>
    <TableCell>
      <StatusBadge tone={account.isLocked ? 'red' : 'green'}>
        {account.isLocked ? 'Đang bị khóa' : 'Đang hoạt động'}
      </StatusBadge>
      {account.isLocked && <PunishmentDetail expiresAtUtc={account.lockoutEndUtc} reason={account.lockReason} />}
      {account.mute && (
        <Box sx={{ mt: 1 }}>
          <StatusBadge tone="amber">Bị cấm đăng bài</StatusBadge>
          <PunishmentDetail expiresAtUtc={account.mute.expiresAtUtc} reason={account.mute.reason} />
        </Box>
      )}
    </TableCell>
    <TableCell sx={{ whiteSpace: 'nowrap' }}>{new Date(account.createdAtUtc).toLocaleDateString('vi-VN')}</TableCell>
    <TableCell>
      <div className="admin-table-actions">
        {!account.isAdministrator && (
          <>
            <button disabled={busyId !== null} onClick={() => onPunish(account, 'mute')} type="button">
              {account.mute ? 'Gỡ cấm đăng bài' : 'Cấm đăng bài'}
            </button>
            <button disabled={busyId !== null} onClick={() => onPunish(account, 'lock')} type="button">
              {account.isLocked ? 'Mở khóa' : 'Khóa tài khoản'}
            </button>
          </>
        )}
        {account.id !== currentUserId && (account.isAdministrator || (account.emailConfirmed && !account.isLocked)) && (
          <button disabled={busyId !== null} onClick={() => onChangeRole(account)} type="button">
            {account.isAdministrator ? 'Thu quyền quản trị' : 'Cấp quyền quản trị'}
          </button>
        )}
      </div>
      {account.id === currentUserId && <span className="admin-table-secondary">Tài khoản của bạn</span>}
    </TableCell>
  </TableRow>
)
