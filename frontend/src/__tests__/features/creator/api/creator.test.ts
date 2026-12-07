import { describe, expect, it } from 'vitest'
import { getCreatorOverview, getCreatorTopics } from '../../../../features/creator/api/creator'
import { mockApi } from '../../../helpers/apiMock'

const metrics = { viewCount: 12, upvoteCount: 3, bookmarkCount: 1, answerCount: 2, followerCount: 1 }

const overview = {
  days: 7,
  startDate: '2026-12-01',
  endDate: '2026-12-07',
  timeZone: 'Asia/Ho_Chi_Minh',
  topicCount: 4,
  totals: metrics,
  period: metrics,
  previousPeriod: { ...metrics, viewCount: 6 },
  series: [{ date: '2026-12-07', ...metrics }],
}

const topic = {
  id: 'topic-1',
  title: 'Cách React JS hoạt động',
  type: 'Article',
  publishedAtUtc: '2026-12-01T10:00:00Z',
  periodViewCount: 5,
  viewCount: 20,
  answerCount: 2,
  upvoteCount: 0,
  bookmarkCount: 1,
  scoreHidden: true,
}

describe('creator api', () => {
  it('asks for the overview of the chosen days', async () => {
    const api = mockApi({ data: overview })

    const result = await getCreatorOverview(7)

    expect(api.url()).toContain('/api/creator/overview?days=7')
    expect(result.previousPeriod.viewCount).toBe(6)
    expect(result.series[0].date).toBe('2026-12-07')
  })

  it('refuses an overview with a missing number', async () => {
    const brokenPeriod = { ...metrics, followerCount: undefined }
    mockApi({ data: { ...overview, period: brokenPeriod } })

    await expect(getCreatorOverview(7)).rejects.toMatchObject({ status: 500 })
  })

  it('sends the sort and the page for the topic table', async () => {
    const page = { items: [topic], page: 2, pageSize: 10, totalItems: 11, totalPages: 2 }
    const api = mockApi({ data: page })

    const result = await getCreatorTopics({ days: 30, sort: 'views', page: 2, pageSize: 10 })

    const url = api.url()
    expect(url).toContain('/api/creator/topics?')
    expect(url).toContain('days=30')
    expect(url).toContain('sort=views')
    expect(url).toContain('page=2')
    expect(result.items[0]).toMatchObject({ title: 'Cách React JS hoạt động', scoreHidden: true })
  })
})
