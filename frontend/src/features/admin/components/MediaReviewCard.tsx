import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import Chip from '@mui/material/Chip'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import { appRoutes } from '../../../app/appRoutes'
import { toMediaUrl } from '../../../shared/api/media'
import type { PendingMedia } from '../types/adminMedia'

const formatDate = (value: string) => new Intl.DateTimeFormat('vi-VN', { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(value))
const formatSize = (bytes: number) => `${(bytes / 1024 / 1024).toFixed(1)} MB`

// Một ảnh hoặc video chờ duyệt: xem ngay trong thẻ, biết ai đăng và trong bài nào, rồi duyệt hoặc gỡ.
export const MediaReviewCard = ({ media, isApproving, isBusy, onApprove, onReject }: {
  media: PendingMedia
  isApproving: boolean
  isBusy: boolean
  onApprove: () => void
  onReject: () => void
}) => {
  const isVideo = media.contentType.startsWith('video/')
  const kind = isVideo ? 'video' : 'ảnh'
  return (
    <article className="admin-panel admin-media-card">
      {isVideo
        // preload="metadata": chỉ tải vài KB thông tin, video chỉ tải khi quản trị viên bấm phát.
        ? <video className="admin-media-card__video" controls playsInline preload="metadata" src={toMediaUrl(media.url)} />
        : <img alt={`Ảnh chờ duyệt trong bài ${media.topic.title}`} className="admin-media-card__video" src={toMediaUrl(media.url)} />}
      <div className="admin-media-card__body">
        <Chip
          label={media.topic.isAwaitingReview ? `Bài mới, chờ ${kind} này để lên` : `${isVideo ? 'Video' : 'Ảnh'} thêm vào bài đã đăng`}
          size="small"
          sx={{ mb: 1, fontWeight: 700 }}
        />
        <Typography component="h2" sx={{ color: 'var(--color-heading)', fontSize: '1rem', fontWeight: 700 }}>
          {/* Bài chưa lên thì chỉ tác giả mở được, nên chỉ ghi tên bài. */}
          {media.topic.isAwaitingReview
            ? media.topic.title
            : <MuiLink component={Link} target="_blank" to={appRoutes.topic(media.topic.id)} underline="hover">{media.topic.title}</MuiLink>}
        </Typography>
        <Typography color="text.secondary" sx={{ mt: 0.5 }} variant="body2">
          Đăng bởi{' '}
          <MuiLink component={Link} target="_blank" to={appRoutes.member(media.uploader.id)} underline="hover">{media.uploader.displayName}</MuiLink>
          {' · '}{formatDate(media.createdAtUtc)}{' · '}{formatSize(media.length)}
        </Typography>
        <Alert severity={media.autoReviewNote ? 'warning' : 'info'} sx={{ mt: 1.5 }}>
          {media.autoReviewNote ?? `Máy chưa quét ${kind} này (đang chờ lượt quét, hoặc chưa bật quét tự động).`}
        </Alert>
        <Stack direction="row" sx={{ mt: 2, flexWrap: 'wrap', gap: 1 }}>
          <Button disabled={isBusy} loading={isApproving} onClick={onApprove} variant="contained">Duyệt, cho hiện</Button>
          <Button color="error" disabled={isBusy} onClick={onReject} variant="outlined">Gỡ {kind}</Button>
        </Stack>
      </div>
    </article>
  )
}
