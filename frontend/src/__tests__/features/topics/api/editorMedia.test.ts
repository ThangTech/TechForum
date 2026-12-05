import { afterEach, describe, expect, it, vi } from 'vitest'
import { uploadEditorMedia } from '../../../../features/topics/api/editorMedia'

const uploaded = {
  id: '00000000-0000-0000-0000-000000000020',
  link: 'https://res.cloudinary.com/demo/image/upload/v1/techforum/images/a.png',
  path: 'https://res.cloudinary.com/demo/image/upload/v1/techforum/images/a.png',
}

const stubUpload = () => {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(uploaded), {
    status: 201,
    headers: { 'Content-Type': 'application/json' },
  }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

const requestedUrl = (fetchMock: ReturnType<typeof vi.fn>) => String(fetchMock.mock.calls[0][0])

afterEach(() => vi.unstubAllGlobals())

describe('uploadEditorMedia', () => {
  const file = new File(['x'], 'a.png', { type: 'image/png' })

  it('uploads images of a post without a usage', async () => {
    const fetchMock = stubUpload()

    await uploadEditorMedia('image', file)

    expect(requestedUrl(fetchMock)).toMatch(/\/api\/media\/images$/)
  })

  // Ảnh trong câu trả lời phải quét xong mới nhận, nên API cần biết ảnh dùng cho câu trả lời.
  it('tells the API when an image is for an answer', async () => {
    const fetchMock = stubUpload()

    await expect(uploadEditorMedia('image', file, 'answer')).resolves.toMatchObject({ id: uploaded.id })
    expect(requestedUrl(fetchMock)).toMatch(/\/api\/media\/images\?usage=answer$/)
  })
})
