import { describe, expect, it } from 'vitest'
import { getAuthorRanking, getTopicRanking } from '../../../../features/rankings/api/rankings'
import { mockApi } from '../../../helpers/apiMock'

const topic = {
  rank: 1,
  id: '00000000-0000-0000-0000-000000000001',
  title: 'Lỗi build Docker',
  type: 'Question',
  category: { id: '00000000-0000-0000-0000-000000000009', name: 'Lập trình', slug: 'lap-trinh' },
  author: { id: 'member-a', displayName: 'Thành viên A' },
  heat: 125,
  viewCount: 40,
  answerCount: 3,
}

const author = {
  rank: 1,
  id: 'member-a',
  displayName: 'Thành viên A',
  avatarUrl: null,
  bio: null,
  heat: 320,
  reputation: 45,
  followerCount: 2,
}

const ranking = (items: unknown[], period = 'week') => ({ period, generatedAtUtc: '2026-12-06T10:00:00Z', items })

describe('rankings api', () => {
  it('asks for the topic ranking of one period and category', async () => {
    const api = mockApi({ data: ranking([topic], 'month') })

    const result = await getTopicRanking({ period: 'month', categoryId: topic.category.id, limit: 50 })

    expect(api.url()).toContain(`/api/rankings/topics?period=month&categoryId=${topic.category.id}&limit=50`)
    expect(result.items[0]).toMatchObject({ title: 'Lỗi build Docker', heat: 125 })
  })

  it('leaves the category out for the overall ranking', async () => {
    const api = mockApi({ data: ranking([]) })

    await getTopicRanking({ period: 'week', limit: 5 })

    expect(api.url()).toContain('/api/rankings/topics?period=week&limit=5')
  })

  it('asks for the author ranking', async () => {
    const api = mockApi({ data: ranking([author], 'all') })

    const result = await getAuthorRanking({ period: 'all', limit: 20 })

    expect(api.url()).toContain('/api/rankings/authors?period=all&limit=20')
    expect(result.items[0]).toMatchObject({ displayName: 'Thành viên A', reputation: 45 })
  })

  it('refuses a ranking in the wrong shape', async () => {
    mockApi({ data: ranking([{ ...topic, heat: '125' }]) })
    await expect(getTopicRanking({ period: 'week', limit: 5 })).rejects.toMatchObject({ status: 500 })

    mockApi({ data: ranking([author], 'year') })
    await expect(getAuthorRanking({ period: 'week', limit: 5 })).rejects.toMatchObject({ status: 500 })
  })
})
