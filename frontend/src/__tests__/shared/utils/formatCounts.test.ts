import { describe, expect, it } from 'vitest'
import { formatCompactCount, formatTimeAgo } from '../../../shared/utils/formatCounts'

describe('compact counts', () => {
  it('keeps small numbers as they are', () => {
    expect(formatCompactCount(0)).toBe('0')
    expect(formatCompactCount(950)).toBe('950')
  })

  it('shortens thousands and millions with a decimal comma', () => {
    expect(formatCompactCount(8600)).toBe('8,6k')
    expect(formatCompactCount(2000)).toBe('2k')
    expect(formatCompactCount(211_400)).toBe('211k')
    expect(formatCompactCount(1_250_000)).toBe('1,3tr')
  })
})

describe('time ago', () => {
  const now = new Date('2026-12-05T12:00:00Z')

  it('says just now under a minute', () => {
    expect(formatTimeAgo('2026-12-05T11:59:30Z', now)).toBe('vừa xong')
  })

  it('uses the largest whole unit', () => {
    expect(formatTimeAgo('2026-12-05T11:55:00Z', now)).toBe('5 phút trước')
    expect(formatTimeAgo('2026-12-02T12:00:00Z', now)).toBe('3 ngày trước')
    expect(formatTimeAgo('2023-11-01T12:00:00Z', now)).toBe('3 năm trước')
  })
})
