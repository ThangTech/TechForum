// Một video trong hàng chờ "Duyệt media" (GET /api/admin/media/pending).
export interface PendingMedia {
  id: string
  url: string
  contentType: string
  length: number
  createdAtUtc: string
  uploader: { id: string; displayName: string }
  topic: { id: string; title: string }
}

export interface PendingMediaPage {
  items: PendingMedia[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}
