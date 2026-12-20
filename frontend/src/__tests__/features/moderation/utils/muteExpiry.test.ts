import { describe, expect, it } from 'vitest'
import { timeUntilExpiry } from '../../../../features/moderation/utils/muteExpiry'

const now = Date.parse('2026-12-20T00:00:00Z')

describe('timeUntilExpiry', () => {
  it('waits until just after the mute ends', () => {
    expect(timeUntilExpiry('2026-12-20T01:00:00Z', now)).toBe(60 * 60 * 1000 + 1000)
  })

  it('never waits longer than one day, because setTimeout cannot', () => {
    expect(timeUntilExpiry('2027-12-20T00:00:00Z', now)).toBe(24 * 60 * 60 * 1000)
  })

  it('does not ask again when there is no end date', () => {
    expect(timeUntilExpiry(null, now)).toBe(false)
  })
})
