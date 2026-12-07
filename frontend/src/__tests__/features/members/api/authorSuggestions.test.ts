import { describe, expect, it } from 'vitest'
import { getAuthorSuggestions } from '../../../../features/members/api/authorSuggestions'
import { mockApi } from '../../../helpers/apiMock'

const suggestion = {
  id: 'member-a',
  displayName: 'Thành viên A',
  avatarUrl: null,
  bio: 'Thích React',
  reputation: 12,
  followerCount: 3,
  reason: 'Viết về #React',
}

describe('author suggestions api', () => {
  it('asks for the suggestions with a limit', async () => {
    const api = mockApi({ data: [suggestion] })

    const result = await getAuthorSuggestions(12)

    expect(api.url()).toContain('/api/author-suggestions?limit=12')
    expect(result[0]).toMatchObject({ displayName: 'Thành viên A', reason: 'Viết về #React' })
  })

  it('refuses suggestions in the wrong shape', async () => {
    mockApi({ data: [{ ...suggestion, reason: null }] })

    await expect(getAuthorSuggestions(12)).rejects.toMatchObject({ status: 500 })
  })
})
