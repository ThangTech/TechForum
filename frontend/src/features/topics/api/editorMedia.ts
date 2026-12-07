import { apiRequest, UPLOAD_TIMEOUT_MS } from '../../../shared/api/client'
import { parseUploadedMedia } from '../../../shared/api/media'
import type { UploadedMedia } from '../../../shared/types/media'
import type { EditorMediaKind, EditorMediaUsage } from '../utils/editorMedia'

// Tải ảnh hoặc video lên (API chuyển sang Cloudinary). apiRequest tự gắn token và làm mới token khi hết hạn.
// Ảnh cho câu trả lời (usage = 'answer') phải quét xong mới nhận, không có ảnh chờ duyệt.
export const uploadEditorMedia = async (kind: EditorMediaKind, file: File, usage: EditorMediaUsage = 'topic'): Promise<UploadedMedia> => {
  const form = new FormData()
  form.append('file', file)
  const path = kind === 'image' ? `/api/media/images${usage === 'answer' ? '?usage=answer' : ''}` : '/api/media/videos'
  const response = await apiRequest<unknown>(path, {
    method: 'POST',
    data: form,
    timeout: UPLOAD_TIMEOUT_MS,
  })
  return parseUploadedMedia(response)
}
