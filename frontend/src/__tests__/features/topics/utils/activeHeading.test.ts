import { describe, expect, it } from 'vitest'
import { listScrollDelta, pickActiveHeading, READING_LINE_PX } from '../../../../features/topics/utils/activeHeading'

const headings = (...tops: number[]) => tops.map((top, index) => ({ id: `h${index + 1}`, top }))

describe('pickActiveHeading', () => {
  it('has no active heading before the reader reaches the first one', () => {
    expect(pickActiveHeading(headings(300, 900, 1500))).toBeNull()
    expect(pickActiveHeading([])).toBeNull()
  })

  it('picks the last heading that has passed the reading line', () => {
    expect(pickActiveHeading(headings(-400, 40, 700))).toBe('h2')
    expect(pickActiveHeading(headings(-900, -300, -20))).toBe('h3')
  })

  it('counts a heading that a table of contents link just scrolled to', () => {
    // Bấm mục lục thì đề mục dừng cách mép trên 93px (24px và chiều cao header).
    expect(pickActiveHeading(headings(-600, 93, 500))).toBe('h2')
    expect(pickActiveHeading(headings(-600, READING_LINE_PX, 500))).toBe('h2')
    expect(pickActiveHeading(headings(-600, READING_LINE_PX + 1, 500))).toBe('h1')
  })
})

describe('listScrollDelta', () => {
  const list = { top: 100, bottom: 400 }

  it('leaves the list alone when the line is already visible', () => {
    expect(listScrollDelta(list, { top: 120, bottom: 150 })).toBe(0)
    expect(listScrollDelta(list, { top: 100, bottom: 400 })).toBe(0)
  })

  it('scrolls up or down just enough to show the whole line', () => {
    expect(listScrollDelta(list, { top: 80, bottom: 110 })).toBe(-20)
    expect(listScrollDelta(list, { top: 390, bottom: 430 })).toBe(30)
  })
})
