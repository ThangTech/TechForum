import { formatNumber } from '../../../shared/i18n/format'
import i18n from '../../../shared/i18n/i18n'

export type EditorMediaKind = 'image' | 'video'
// Bài viết có ảnh và video; câu trả lời chỉ có ảnh.
export type EditorMediaUsage = 'topic' | 'answer'

// Giống giới hạn của API (/api/media/images và /api/media/videos), kiểm tra trước để khỏi tải tệp sai lên.
// Tên loại tệp và lời khuyên nằm trong từ điển topics (media.image, media.video).
const mediaRules = {
  image: {
    types: ['image/png', 'image/jpeg', 'image/gif', 'image/webp'],
    maxBytes: 5 * 1024 * 1024,
  },
  video: {
    types: ['video/mp4', 'video/webm'],
    maxBytes: 20 * 1024 * 1024,
  },
}

// Giống Media:MaxVideoSeconds của API: đủ cho một đoạn quay màn hình mô tả lỗi.
export const MAX_VIDEO_SECONDS = 120

const formatMegabytes = (bytes: number) => `${formatNumber(bytes / 1024 / 1024, { maximumFractionDigits: 1 })} MB`

// "3 phút 20 giây", "45 giây".
const formatDuration = (seconds: number) => {
  const whole = Math.round(seconds)
  const minutes = Math.floor(whole / 60)
  const rest = whole % 60
  const secondsText = i18n.t('topics:media.seconds', { count: rest })
  if (minutes === 0) return secondsText
  const minutesText = i18n.t('topics:media.minutes', { count: minutes })
  return rest === 0 ? minutesText : `${minutesText} ${secondsText}`
}

export const describeTooLongVideo = (seconds: number) =>
  i18n.t('topics:media.tooLong', { duration: formatDuration(seconds), max: formatDuration(MAX_VIDEO_SECONDS) })

export const MAX_CONTENT_CHARACTERS = 100000

export const getMediaAccept = (kind: EditorMediaKind): string => mediaRules[kind].types.join(',')

// Tệp kéo thả hoặc dán vào: là ảnh, video, hay không dùng được.
export const getMediaKind = (file: File): EditorMediaKind | null => {
  if (file.type.startsWith('image/')) return 'image'
  if (file.type.startsWith('video/')) return 'video'
  return null
}

// Câu báo lỗi khi tệp không đúng loại hoặc quá lớn (nói rõ tệp nặng bao nhiêu), null khi tệp dùng được.
export const checkMediaFile = (kind: EditorMediaKind, file: File): string | null => {
  const rule = mediaRules[kind]
  const name = i18n.t(`topics:media.${kind}.name`)
  if (!rule.types.includes(file.type)) return i18n.t('topics:media.wrongType', { name, types: i18n.t(`topics:media.${kind}.types`) })
  if (file.size > rule.maxBytes) {
    return i18n.t('topics:media.tooBig', {
      name,
      size: formatMegabytes(file.size),
      max: formatMegabytes(rule.maxBytes),
      tip: i18n.t(`topics:media.${kind}.tooBigTip`),
    })
  }
  return null
}

// Thời lượng video (giây) đọc từ phần đầu tệp, null khi trình duyệt không đọc được (ví dụ một số tệp WebM quay
// bằng trình duyệt không ghi thời lượng). Khi đó API vẫn kiểm tra lại sau khi tải lên.
export const readVideoSeconds = (file: File): Promise<number | null> => new Promise((resolve) => {
  const video = document.createElement('video')
  const url = URL.createObjectURL(file)
  const finish = (seconds: number | null) => {
    URL.revokeObjectURL(url)
    video.removeAttribute('src')
    resolve(seconds)
  }
  video.preload = 'metadata'
  video.onloadedmetadata = () => finish(Number.isFinite(video.duration) ? video.duration : null)
  video.onerror = () => finish(null)
  video.src = url
})

// Chỉ nhận link http/https, thêm https:// khi người dùng gõ thiếu (ví dụ "github.com").
export const normalizeLinkUrl = (input: string): string | null => {
  const text = input.trim()
  if (text === '') return null
  const withScheme = /^[a-z][a-z\d+.-]*:/i.test(text) ? text : `https://${text}`
  try {
    const url = new URL(withScheme)
    return url.protocol === 'http:' || url.protocol === 'https:' ? url.href : null
  } catch {
    return null
  }
}
