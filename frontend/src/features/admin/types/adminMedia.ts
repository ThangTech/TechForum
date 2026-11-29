// Một video trong hàng chờ "Duyệt media" (GET /api/admin/media/pending).
export interface PendingMedia {
  id: string
  url: string
  contentType: string
  length: number
  createdAtUtc: string
  // Kết luận của máy quét (Gemini) khi nó không tự quyết được; null khi máy chưa quét hoặc chưa bật.
  autoReviewNote: string | null
  uploader: { id: string; displayName: string }
  // isAwaitingReview: bài mới đang chờ video này để lên; false là video thêm vào bài đã đăng.
  topic: { id: string; title: string; isAwaitingReview: boolean }
}

export interface PendingMediaPage {
  items: PendingMedia[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}
