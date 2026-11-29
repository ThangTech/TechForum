import { afterEach, describe, expect, it, vi } from 'vitest'
import { approveMedia, getPendingMedia, rejectMedia } from '../../../../features/admin/api/adminMedia'

const jsonResponse = (value: unknown, status = 200) => new Response(JSON.stringify(value), {
  status,
  headers: { 'Content-Type': 'application/json' },
})

const media = {
  id: '00000000-0000-0000-0000-000000000020',
  url: 'https://res.cloudinary.com/demo/video/upload/v1/techforum/videos/a.mp4',
  contentType: 'video/mp4',
  length: 1024,
  createdAtUtc: '2026-11-29T10:00:00Z',
  autoReviewNote: 'AI: không chắc (60%)',
  uploader: { id: 'member', displayName: 'An' },
  topic: { id: '00000000-0000-0000-0000-000000000010', title: 'Lỗi build', isAwaitingReview: true },
}

afterEach(() => vi.unstubAllGlobals())

describe('admin media review', () => {
  it('reads a page of videos that wait for review', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse({ items: [media], page: 2, pageSize: 10, totalItems: 11, totalPages: 2 }))
    vi.stubGlobal('fetch', fetchMock)

    const page = await getPendingMedia(2, 10)

    expect(fetchMock.mock.calls[0][0]).toContain('/api/admin/media/pending?page=2&pageSize=10')
    expect(page.items[0].topic.title).toBe('Lỗi build')
  })

  it('rejects a video without its post', async () => {
    const { topic: _topic, ...withoutTopic } = media
    void _topic
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(jsonResponse({ items: [withoutTopic], page: 1, pageSize: 10, totalItems: 1, totalPages: 1 })))

    await expect(getPendingMedia(1, 10)).rejects.toMatchObject({ status: 500 })
  })

  it('approves with an empty POST and rejects with the reason', async () => {
    const fetchMock = vi.fn().mockImplementation(() => Promise.resolve(new Response(null, { status: 204 })))
    vi.stubGlobal('fetch', fetchMock)

    await approveMedia(media.id)
    await rejectMedia(media.id, 'Không phù hợp')

    const [approveUrl, approveInit] = fetchMock.mock.calls[0] as [string, RequestInit]
    const [rejectUrl, rejectInit] = fetchMock.mock.calls[1] as [string, RequestInit]
    expect(approveUrl).toContain(`/api/admin/media/${media.id}/approve`)
    expect(approveInit.method).toBe('POST')
    expect(rejectUrl).toContain(`/api/admin/media/${media.id}/reject`)
    expect(JSON.parse(String(rejectInit.body))).toEqual({ reason: 'Không phù hợp' })
  })
})
