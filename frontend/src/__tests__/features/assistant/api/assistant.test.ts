import { describe, expect, it } from 'vitest'
import { askAssistant } from '../../../../features/assistant/api/assistant'
import { mockApi } from '../../../helpers/apiMock'

const topicId = '00000000-0000-0000-0000-000000000003'

describe('askAssistant', () => {
  it('returns the original text and the cleaned HTML', async () => {
    const api = mockApi({ data: { text: '**Có**', html: '<p><strong>Có</strong></p>' } })

    const reply = await askAssistant(topicId, 'Có nên dùng không?', [])

    expect(api.url()).toContain(`/api/assistant/topics/${topicId}/ask`)
    expect(reply).toEqual({ text: '**Có**', html: '<p><strong>Có</strong></p>' })
  })

  it('rejects an answer without its HTML', async () => {
    mockApi({ data: { text: 'Có' } })

    await expect(askAssistant(topicId, 'Có nên dùng không?', [])).rejects.toThrow()
  })
})
