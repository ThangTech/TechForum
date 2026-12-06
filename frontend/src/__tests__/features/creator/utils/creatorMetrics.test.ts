import { describe, expect, it } from 'vitest'
import {
  describeChange,
  fullDate,
  readCreatorMetric,
  readCreatorRange,
  readCreatorSort,
  shortDate,
} from '../../../../features/creator/utils/creatorMetrics'

describe('describeChange', () => {
  it('gives the change in percent against the previous period', () => {
    expect(describeChange(15, 10)).toEqual({ tone: 'up', text: '+50% so với kỳ trước' })
    expect(describeChange(5, 20)).toEqual({ tone: 'down', text: '−75% so với kỳ trước' })
  })

  it('counts the new ones when the previous period had none', () => {
    expect(describeChange(4, 0)).toEqual({ tone: 'up', text: '+4 so với kỳ trước' })
  })

  it('says when nothing changed, and never shows 0% for a small change', () => {
    expect(describeChange(3, 3)).toEqual({ tone: 'same', text: 'Bằng kỳ trước' })
    expect(describeChange(1001, 1000)).toEqual({ tone: 'up', text: '+<1% so với kỳ trước' })
  })
})

describe('reading the address', () => {
  it('keeps the offered values and falls back to the defaults', () => {
    expect(readCreatorRange('7')).toBe(7)
    expect(readCreatorRange('14')).toBe(30)
    expect(readCreatorSort('views')).toBe('views')
    expect(readCreatorSort('score')).toBe('newest')
    expect(readCreatorMetric('followerCount')).toBe('followerCount')
    expect(readCreatorMetric('')).toBe('viewCount')
  })
})

describe('dates', () => {
  it('writes the dates the Vietnamese way', () => {
    expect(shortDate('2026-12-07')).toBe('07/12')
    expect(fullDate('2026-12-07')).toBe('07/12/2026')
  })
})
