import { describe, expect, it } from 'vitest'
import { getMemberAnswers } from '../../../../features/members/api/profiles'
import { getTopics } from '../../../../features/topics/api/topics'
import { mockApi } from '../../../helpers/apiMock'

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

describe('profile content', () => {
  it('asks for the answers of a member with the chosen sort', async () => {
    const api = mockApi({ data: page([answer]) })

    const result = await getMemberAnswers('member-a', { page: 2, pageSize: 10, sort: 'top' })

    expect(api.url()).toContain('/api/profiles/member-a/answers?page=2&pageSize=10&sort=top')
    expect(result.items[0]).toMatchObject({ topicTitle: 'Lỗi build Docker', isAccepted: true })
  })

  it('refuses an answer list in the wrong shape', async () => {
    mockApi({ data: page([{ ...answer, score: '3' }]) })

    await expect(getMemberAnswers('member-a', { page: 1, pageSize: 10, sort: 'latest' })).rejects.toMatchObject({ status: 500 })
  })

  // Tab Bài viết / Câu hỏi dùng danh sách bài công khai, lọc theo tác giả.
  it('lists the public posts of one member', async () => {
    const api = mockApi({ data: page([]) })

    await getTopics({ authorId: 'member-a', type: 'Question', sort: 'top', page: 1, pageSize: 10 })

    expect(api.url()).toContain('/api/topics?authorId=member-a&type=Question&sort=top&page=1&pageSize=10')
  })
})
