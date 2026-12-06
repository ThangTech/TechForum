import { afterEach, describe, expect, it, vi } from 'vitest'
import { getCreatorOverview, getCreatorTopics } from '../../../../features/creator/api/creator'

const jsonResponse = (value: unknown) => new Response(JSON.stringify(value), {
  status: 200,
  headers: { 'Content-Type': 'application/json' },
})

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

afterEach(() => vi.unstubAllGlobals())

describe('creator api', () => {
  it('asks for the overview of the chosen days', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse(overview))
    vi.stubGlobal('fetch', fetchMock)

    const result = await getCreatorOverview(7)

    expect(String(fetchMock.mock.calls[0][0])).toContain('/api/creator/overview?days=7')
    expect(result.previousPeriod.viewCount).toBe(6)
    expect(result.series[0].date).toBe('2026-12-07')
  })

  it('refuses an overview with a missing number', async () => {
    const brokenPeriod = { ...metrics, followerCount: undefined }
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(jsonResponse({ ...overview, period: brokenPeriod })))

    await expect(getCreatorOverview(7)).rejects.toMatchObject({ status: 500 })
  })

  it('sends the sort and the page for the topic table', async () => {
    const page = { items: [topic], page: 2, pageSize: 10, totalItems: 11, totalPages: 2 }
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse(page))
    vi.stubGlobal('fetch', fetchMock)

    const result = await getCreatorTopics({ days: 30, sort: 'views', page: 2, pageSize: 10 })

    const url = String(fetchMock.mock.calls[0][0])
    expect(url).toContain('/api/creator/topics?')
    expect(url).toContain('days=30')
    expect(url).toContain('sort=views')
    expect(url).toContain('page=2')
    expect(result.items[0]).toMatchObject({ title: 'Cách React JS hoạt động', scoreHidden: true })
  })
})
