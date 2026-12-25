import Box, { type BoxProps } from '@mui/material/Box'
import { useEffect, useMemo, useRef } from 'react'
import { addCodeButtons, highlightCodeBlocks } from '../../features/topics/utils/codeHighlight'

type RichHtmlProps = Omit<BoxProps, 'children' | 'dangerouslySetInnerHTML'> & {
  // HTML that the backend already cleaned (an article, an answer, a preview).
  html: string
  // Có thì mỗi khối code có thêm một nút mang nhãn này (class code-explain); nơi dùng tự bắt sự kiện bấm.
  codeButtonLabel?: string
}

// Shows the cleaned HTML of the content and colours its code blocks. It runs again when the HTML changes.
export const RichHtml = ({ html, codeButtonLabel, ...boxProps }: RichHtmlProps) => {
  const ref = useRef<HTMLDivElement>(null)
  // Giữ nguyên object khi HTML không đổi: React so object này theo tham chiếu, nếu mỗi lần vẽ lại là object mới thì
  // nó ghi lại nội dung và làm mất màu đã tô cho khối code.
  const markup = useMemo(() => ({ __html: html }), [html])

  useEffect(() => {
    if (ref.current) highlightCodeBlocks(ref.current)
  }, [html])

  useEffect(() => {
    if (ref.current && codeButtonLabel) return addCodeButtons(ref.current, codeButtonLabel)
  }, [html, codeButtonLabel])

  return <Box {...boxProps} dangerouslySetInnerHTML={markup} ref={ref} />
}
