import { describe, expect, it } from 'vitest'
import { approveMedia, getPendingMedia, rejectMedia } from '../../../../features/admin/api/adminMedia'
import { mockApi } from '../../../helpers/apiMock'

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

describe('admin media review', () => {
  it('reads a page of videos that wait for review', async () => {
    const api = mockApi({ data: { items: [media], page: 2, pageSize: 10, totalItems: 11, totalPages: 2 } })

    const page = await getPendingMedia(2, 10)

    expect(api.url()).toContain('/api/admin/media/pending?page=2&pageSize=10')
    expect(page.items[0].topic.title).toBe('Lỗi build')
  })

  it('rejects a video without its post', async () => {
    const { topic: _topic, ...withoutTopic } = media
    void _topic
    mockApi({ data: { items: [withoutTopic], page: 1, pageSize: 10, totalItems: 1, totalPages: 1 } })

    await expect(getPendingMedia(1, 10)).rejects.toMatchObject({ status: 500 })
  })

  it('approves with an empty POST and rejects with the reason', async () => {
    const api = mockApi({ status: 204 })

    await approveMedia(media.id)
    await rejectMedia(media.id, 'Không phù hợp')

    expect(api.url(0)).toContain(`/api/admin/media/${media.id}/approve`)
    expect(api.requests[0].method).toBe('post')
    expect(api.url(1)).toContain(`/api/admin/media/${media.id}/reject`)
    expect(api.json(1)).toEqual({ reason: 'Không phù hợp' })
  })
})
