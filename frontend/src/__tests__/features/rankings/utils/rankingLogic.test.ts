import { describe, expect, it } from 'vitest'
import { parsePeriod } from '../../../../features/rankings/utils/rankingLogic'

describe('parsePeriod', () => {
  it('keeps a known period from the address', () => {
    expect(parsePeriod('day')).toBe('day')
    expect(parsePeriod('all')).toBe('all')
  })

  it('falls back to this week for a missing or unknown period', () => {
    expect(parsePeriod(null)).toBe('week')
    expect(parsePeriod('year')).toBe('week')
  })
})
