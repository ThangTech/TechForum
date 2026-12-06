import { afterEach, describe, expect, it, vi } from 'vitest'
import { getAuthorSuggestions } from '../../../../features/members/api/authorSuggestions'

const jsonResponse = (value: unknown) => new Response(JSON.stringify(value), {
  status: 200,
  headers: { 'Content-Type': 'application/json' },
})

const suggestion = {
  id: 'member-a',
  displayName: 'Thành viên A',
  avatarUrl: null,
  bio: 'Thích React',
  reputation: 12,
  followerCount: 3,
  reason: 'Viết về #React',
}

afterEach(() => vi.unstubAllGlobals())

describe('author suggestions api', () => {
  it('asks for the suggestions with a limit', async () => {
    const fetchMock = vi.fn().mockResolvedValue(jsonResponse([suggestion]))
    vi.stubGlobal('fetch', fetchMock)

    const result = await getAuthorSuggestions(12)

    expect(String(fetchMock.mock.calls[0][0])).toContain('/api/author-suggestions?limit=12')
    expect(result[0]).toMatchObject({ displayName: 'Thành viên A', reason: 'Viết về #React' })
  })

  it('refuses suggestions in the wrong shape', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(jsonResponse([{ ...suggestion, reason: null }])))

    await expect(getAuthorSuggestions(12)).rejects.toMatchObject({ status: 500 })
  })
})
