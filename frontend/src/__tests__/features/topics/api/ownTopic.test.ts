import { afterEach, describe, expect, it, vi } from 'vitest'
import { createTopic, getMyTopic, getMyTopics } from '../../../../features/topics/api/topics'

const jsonResponse = (value: unknown, status = 200) => new Response(JSON.stringify(value), {
  status,
  headers: { 'Content-Type': 'application/json' },
})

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

afterEach(() => vi.unstubAllGlobals())

describe('own topic', () => {
  // Bài có video chờ duyệt được lưu với trạng thái "pending": lưu xong và mở lại để sửa đều phải đọc được.
  it.each(['draft', 'published', 'pending'])('accepts a saved post with status %s', async (status) => {
    vi.stubGlobal('fetch', vi.fn().mockImplementation(() => Promise.resolve(jsonResponse(ownTopic(status)))))

    await expect(createTopic({
      title: 'x', summary: 'y', bodyHtml: '', type: 'question', categoryId: 'c', tagIds: [], mediaIds: [], publish: true,
    } as never)).resolves.toMatchObject({ status })
    await expect(getMyTopic('00000000-0000-0000-0000-000000000010')).resolves.toMatchObject({ status })
  })

  it('still refuses an unknown status', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(jsonResponse(ownTopic('archived'))))

    await expect(getMyTopic('00000000-0000-0000-0000-000000000010')).rejects.toMatchObject({ status: 500 })
  })

  // Tab "Bản nháp" của trang Nội dung của tôi gửi trạng thái cho API.
  it('asks only for drafts when the drafts tab is open', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse({ items: [], page: 1, pageSize: 10, totalItems: 0, totalPages: 0 }))
    vi.stubGlobal('fetch', fetchMock)

    await getMyTopics({ page: 1, pageSize: 10, status: 'draft' })

    expect(String(fetchMock.mock.calls[0][0])).toContain('/api/topics/mine?page=1&pageSize=10&status=draft')
  })
})
