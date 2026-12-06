import { describe, expect, it } from 'vitest'
import { pickSuggestionGroup } from '../../../../features/members/utils/suggestionGroups'

describe('pickSuggestionGroup', () => {
  const authors = ['a', 'b', 'c', 'd', 'e', 'f', 'g']

  it('shows the groups one after another', () => {
    expect(pickSuggestionGroup(authors, 0, 3)).toEqual(['a', 'b', 'c'])
    expect(pickSuggestionGroup(authors, 1, 3)).toEqual(['d', 'e', 'f'])
    expect(pickSuggestionGroup(authors, 2, 3)).toEqual(['g'])
  })

  it('goes back to the first group after the last one', () => {
    expect(pickSuggestionGroup(authors, 3, 3)).toEqual(['a', 'b', 'c'])
  })

  it('gives nothing for an empty list', () => {
    expect(pickSuggestionGroup([], 4, 3)).toEqual([])
  })
})
