import { afterEach, describe, expect, it, vi } from 'vitest'
import { getMemberAnswers } from '../../../../features/members/api/profiles'
import { getTopics } from '../../../../features/topics/api/topics'

const jsonResponse = (value: unknown) => new Response(JSON.stringify(value), {
  status: 200,
  headers: { 'Content-Type': 'application/json' },
})

const answer = {
  id: '00000000-0000-0000-0000-000000000020',
  topicId: '00000000-0000-0000-0000-000000000001',
  topicTitle: 'Lỗi build Docker',
  excerpt: 'Xóa node_modules rồi cài lại.',
  createdAtUtc: '2026-12-01T10:00:00Z',
  score: 3,
  scoreHidden: false,
  isAccepted: true,
  isReply: false,
}

const page = (items: unknown[]) => ({ items, page: 1, pageSize: 10, totalItems: items.length, totalPages: 1 })

const requestedUrl = (fetchMock: ReturnType<typeof vi.fn>) => String(fetchMock.mock.calls[0][0])

afterEach(() => vi.unstubAllGlobals())

describe('profile content', () => {
  it('asks for the answers of a member with the chosen sort', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse(page([answer])))
    vi.stubGlobal('fetch', fetchMock)

    const result = await getMemberAnswers('member-a', { page: 2, pageSize: 10, sort: 'top' })

    expect(requestedUrl(fetchMock)).toContain('/api/profiles/member-a/answers?page=2&pageSize=10&sort=top')
    expect(result.items[0]).toMatchObject({ topicTitle: 'Lỗi build Docker', isAccepted: true })
  })

  it('refuses an answer list in the wrong shape', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(jsonResponse(page([{ ...answer, score: '3' }]))))

    await expect(getMemberAnswers('member-a', { page: 1, pageSize: 10, sort: 'latest' })).rejects.toMatchObject({ status: 500 })
  })

  // Tab Bài viết / Câu hỏi dùng danh sách bài công khai, lọc theo tác giả.
  it('lists the public posts of one member', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse(page([])))
    vi.stubGlobal('fetch', fetchMock)

    await getTopics({ authorId: 'member-a', type: 'Question', sort: 'top', page: 1, pageSize: 10 })

    expect(requestedUrl(fetchMock)).toContain('/api/topics?authorId=member-a&type=Question&sort=top&page=1&pageSize=10')
  })
})
