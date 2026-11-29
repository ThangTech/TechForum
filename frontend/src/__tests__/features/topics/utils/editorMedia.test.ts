import { describe, expect, it } from 'vitest'
import { checkMediaFile, describeTooLongVideo, getMediaKind, normalizeLinkUrl } from '../../../../features/topics/utils/editorMedia'

const fileOf = (type: string, size: number) => {
  const file = new File(['x'], 'tep', { type })
  Object.defineProperty(file, 'size', { value: size })
  return file
}

describe('describeTooLongVideo', () => {
  it('says how long the video is and how long it may be', () => {
    expect(describeTooLongVideo(200)).toContain('3 phút 20 giây, tối đa 2 phút')
  })
})

describe('checkMediaFile', () => {
  it('says how large a file is when it is too large', () => {
    expect(checkMediaFile('video', fileOf('video/mp4', 34.2 * 1024 * 1024))).toContain('nặng 34,2 MB, tối đa 20 MB')
  })

  it('accepts a picture and a video inside the limits of the API', () => {
    expect(checkMediaFile('image', fileOf('image/webp', 5 * 1024 * 1024))).toBeNull()
    expect(checkMediaFile('video', fileOf('video/mp4', 20 * 1024 * 1024))).toBeNull()
  })

  it('refuses a wrong type or a file that is too large', () => {
    expect(checkMediaFile('image', fileOf('image/svg+xml', 100))).toContain('PNG, JPEG, GIF hoặc WebP')
    expect(checkMediaFile('image', fileOf('image/png', 5 * 1024 * 1024 + 1))).toContain('5 MB')
    expect(checkMediaFile('video', fileOf('video/quicktime', 100))).toContain('MP4 hoặc WebM')
    expect(checkMediaFile('video', fileOf('video/mp4', 20 * 1024 * 1024 + 1))).toContain('20 MB')
  })
})

describe('getMediaKind', () => {
  it('tells a dropped picture from a video and ignores other files', () => {
    expect(getMediaKind(fileOf('image/png', 1))).toBe('image')
    expect(getMediaKind(fileOf('video/webm', 1))).toBe('video')
    expect(getMediaKind(fileOf('application/pdf', 1))).toBeNull()
  })
})

describe('normalizeLinkUrl', () => {
  it('adds https:// to an address typed without it', () => {
    expect(normalizeLinkUrl(' github.com/ThangTech ')).toBe('https://github.com/ThangTech')
  })

  it('keeps http and https links and refuses other schemes', () => {
    expect(normalizeLinkUrl('http://example.com')).toBe('http://example.com/')
    expect(normalizeLinkUrl('javascript:alert(1)')).toBeNull()
    expect(normalizeLinkUrl('   ')).toBeNull()
  })
})
