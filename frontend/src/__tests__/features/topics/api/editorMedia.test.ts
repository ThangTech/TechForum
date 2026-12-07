import { describe, expect, it } from 'vitest'
import { uploadEditorMedia } from '../../../../features/topics/api/editorMedia'
import { UPLOAD_TIMEOUT_MS } from '../../../../shared/api/client'
import { mockApi } from '../../../helpers/apiMock'

const uploaded = {
  id: '00000000-0000-0000-0000-000000000020',
  link: 'https://res.cloudinary.com/demo/image/upload/v1/techforum/images/a.png',
  path: 'https://res.cloudinary.com/demo/image/upload/v1/techforum/images/a.png',
}

describe('uploadEditorMedia', () => {
  const file = new File(['x'], 'a.png', { type: 'image/png' })

  it('uploads images of a post without a usage', async () => {
    const api = mockApi({ status: 201, data: uploaded })

    await uploadEditorMedia('image', file)

    expect(api.url()).toMatch(/\/api\/media\/images$/)
  })

  // Ảnh trong câu trả lời phải quét xong mới nhận, nên API cần biết ảnh dùng cho câu trả lời.
  it('tells the API when an image is for an answer', async () => {
    const api = mockApi({ status: 201, data: uploaded })

    await expect(uploadEditorMedia('image', file, 'answer')).resolves.toMatchObject({ id: uploaded.id })
    expect(api.url()).toMatch(/\/api\/media\/images\?usage=answer$/)
  })

  it('sends the file as a form and waits longer than a normal request', async () => {
    const api = mockApi({ status: 201, data: uploaded })

    await uploadEditorMedia('video', file)

    expect(api.url()).toMatch(/\/api\/media\/videos$/)
    const form = api.requests[0].data as FormData
    expect(form).toBeInstanceOf(FormData)
    expect(form.get('file')).toBeInstanceOf(File)
    expect(api.requests[0].timeout).toBe(UPLOAD_TIMEOUT_MS)
  })
})
