import Mention from '@tiptap/extension-mention'
import type { SuggestionProps } from '@tiptap/suggestion'
import type { MentionCandidate, MentionTarget } from '../types/mentions'

const MEMBER_PATH = '/members/'

// Tên thành viên trong câu trả lời, lưu thành <a href="/members/{id}" data-type="mention">@Tên</a>.
// Là một liên kết nên bấm vào mở hồ sơ, và API đọc được ai đang được nhắc.
// onTargetChange nhận đoạn "@..." đang gõ, hoặc null khi không còn gõ tên nữa.
export const createMentionNode = (onTargetChange: (target: MentionTarget | null) => void) => {
  const reportTarget = (props: SuggestionProps) => onTargetChange({
    keyword: props.query.trim(),
    getRect: () => props.clientRect?.() ?? new DOMRect(),
    insert: (member: MentionCandidate) => props.command({ id: member.id, label: member.displayName }),
  })

  return Mention.extend({
    addAttributes: () => ({
      id: {
        default: null,
        parseHTML: (element: HTMLElement) => element.getAttribute('href')?.replace(MEMBER_PATH, ''),
      },
      label: {
        default: null,
        parseHTML: (element: HTMLElement) => element.textContent?.replace(/^@/, ''),
      },
    }),
    // Ưu tiên cao hơn link thường (50), nếu không tên sẽ bị đọc thành link khi sửa câu trả lời.
    parseHTML: () => [{ tag: 'a[data-type="mention"]', priority: 60 }],
    renderHTML: ({ node }) => ['a', { href: `${MEMBER_PATH}${node.attrs.id}`, 'data-type': 'mention' }, `@${node.attrs.label}`],
    onBlur: () => onTargetChange(null),
  }).configure({
    suggestion: {
      char: '@',
      // Tên người Việt thường có dấu cách.
      allowSpaces: true,
      render: () => ({
        onStart: reportTarget,
        onUpdate: reportTarget,
        onExit: () => onTargetChange(null),
      }),
    },
  })
}
