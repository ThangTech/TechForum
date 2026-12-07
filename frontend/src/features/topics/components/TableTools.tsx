import type { useRichTextEditor } from '../hooks/useRichTextEditor'
import { useTranslation } from 'react-i18next'

type RichTextEditor = ReturnType<typeof useRichTextEditor>

// Các nút sửa bảng, chỉ hiện khi con trỏ đang nằm trong bảng. Dùng chữ thay vì biểu tượng để người dùng khỏi đoán.
export const TableTools = ({ editor }: { editor: RichTextEditor }) => {
  const { t } = useTranslation('topics')
  const { table } = editor.commands
  if (!editor.state.isTable || editor.html.isOpen) return null

  const actions = [
    { label: t('editor.table.addRow'), title: t('editor.table.addRowTitle'), run: table.addRow },
    { label: t('editor.table.addColumn'), title: t('editor.table.addColumnTitle'), run: table.addColumn },
    { label: t('editor.table.deleteRow'), title: t('editor.table.deleteRowTitle'), run: table.deleteRow },
    { label: t('editor.table.deleteColumn'), title: t('editor.table.deleteColumnTitle'), run: table.deleteColumn },
    { label: t('editor.table.headerRow'), title: t('editor.table.headerRowTitle'), run: table.toggleHeaderRow },
    { label: t('editor.table.remove'), title: t('editor.table.removeTitle'), run: table.remove },
  ]

  return (
    <div aria-label={t('editor.table.label')} className="rich-editor__table-tools" role="toolbar">
      {actions.map((action) => (
        <button
          className="rich-editor__table-tool"
          key={action.label}
          onClick={action.run}
          // Giữ con trỏ trong bảng khi bấm nút.
          onMouseDown={(event) => event.preventDefault()}
          title={action.title}
          type="button"
        >
          {action.label}
        </button>
      ))}
    </div>
  )
}
