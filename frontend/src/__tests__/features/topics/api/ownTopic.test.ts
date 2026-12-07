import { describe, expect, it } from 'vitest'
import { createTopic, getMyTopic, getMyTopics } from '../../../../features/topics/api/topics'
import { mockApi } from '../../../helpers/apiMock'

const ownTopic = (status: string) => ({
  id: '00000000-0000-0000-0000-000000000010',
  title: 'Lỗi build Docker trên Windows',
  slug: 'loi-build-docker-tren-windows',
  summary: 'Tóm tắt có hơn hai mươi ký tự cho bài.',
  bodyHtml: '<p>Video lỗi</p><video controls src="https://res.cloudinary.com/demo/video/upload/v1/techforum/videos/a.mp4"></video>',
  type: 'question',
  status,
  category: { id: '00000000-0000-0000-0000-000000000002', name: 'Lập trình', slug: 'lap-trinh' },
  tags: [],
  media: [{ id: '00000000-0000-0000-0000-000000000020', path: 'https://res.cloudinary.com/demo/video/upload/v1/techforum/videos/a.mp4', contentType: 'video/mp4' }],
  createdAtUtc: '2026-12-01T10:00:00Z',
  publishedAtUtc: null,
})

describe('own topic', () => {
  // Bài có video chờ duyệt được lưu với trạng thái "pending": lưu xong và mở lại để sửa đều phải đọc được.
  it.each(['draft', 'published', 'pending'])('accepts a saved post with status %s', async (status) => {
    mockApi({ data: ownTopic(status) })

    await expect(createTopic({
      title: 'x', summary: 'y', bodyHtml: '', type: 'question', categoryId: 'c', tagIds: [], mediaIds: [], publish: true,
    } as never)).resolves.toMatchObject({ status })
    await expect(getMyTopic('00000000-0000-0000-0000-000000000010')).resolves.toMatchObject({ status })
  })

  it('still refuses an unknown status', async () => {
    mockApi({ data: ownTopic('archived') })

    await expect(getMyTopic('00000000-0000-0000-0000-000000000010')).rejects.toMatchObject({ status: 500 })
  })

  // Tab "Bản nháp" của trang Nội dung của tôi gửi trạng thái cho API.
  it('asks only for drafts when the drafts tab is open', async () => {
    const api = mockApi({ data: { items: [], page: 1, pageSize: 10, totalItems: 0, totalPages: 0 } })

    await getMyTopics({ page: 1, pageSize: 10, status: 'draft' })

    expect(api.url()).toContain('/api/topics/mine?page=1&pageSize=10&status=draft')
  })
})
