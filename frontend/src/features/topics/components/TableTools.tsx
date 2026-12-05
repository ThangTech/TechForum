import type { useRichTextEditor } from '../hooks/useRichTextEditor'

type RichTextEditor = ReturnType<typeof useRichTextEditor>

// Các nút sửa bảng, chỉ hiện khi con trỏ đang nằm trong bảng. Dùng chữ thay vì biểu tượng để người dùng khỏi đoán.
export const TableTools = ({ editor }: { editor: RichTextEditor }) => {
  const { table } = editor.commands
  if (!editor.state.isTable || editor.html.isOpen) return null

  const actions = [
    { label: '+ Hàng', title: 'Thêm hàng bên dưới', run: table.addRow },
    { label: '+ Cột', title: 'Thêm cột bên phải', run: table.addColumn },
    { label: 'Xóa hàng', title: 'Xóa hàng đang chọn', run: table.deleteRow },
    { label: 'Xóa cột', title: 'Xóa cột đang chọn', run: table.deleteColumn },
    { label: 'Hàng tiêu đề', title: 'Bật hoặc tắt hàng tiêu đề', run: table.toggleHeaderRow },
    { label: 'Xóa bảng', title: 'Xóa cả bảng', run: table.remove },
  ]

  return (
    <div aria-label="Sửa bảng" className="rich-editor__table-tools" role="toolbar">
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
