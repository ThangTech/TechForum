import Typography from '@mui/material/Typography'
import { EditorContent } from '@tiptap/react'
import { useRef, type ChangeEvent, type ReactNode } from 'react'
import '../../topics/styles/richEditor.css'
import { CodeLanguageSelect } from '../../topics/components/CodeLanguageSelect'
import {
  BoldIcon, BulletListIcon, CodeIcon, ImageIcon, InlineCodeIcon, ItalicIcon, LinkIcon, OrderedListIcon, QuoteIcon, RedoIcon, TableIcon,
  UndoIcon,
} from '../../topics/components/EditorIcons'
import { LinkDialog } from '../../topics/components/LinkDialog'
import { TableTools } from '../../topics/components/TableTools'
import type { useRichTextEditor } from '../../topics/hooks/useRichTextEditor'
import { getMediaAccept } from '../../topics/utils/editorMedia'
import type { useMentionPicker } from '../hooks/useMentionPicker'
import { MentionList } from './MentionList'
import { useTranslation } from 'react-i18next'
import { formatNumber } from '../../../shared/i18n/format'

type AnswerRichEditor = ReturnType<typeof useRichTextEditor>

interface AnswerEditorProps {
  editor: AnswerRichEditor
  mentionPicker: ReturnType<typeof useMentionPicker>
}

interface ToolProps {
  label: string
  active?: boolean
  disabled?: boolean
  onClick: () => void
  children: ReactNode
}

const Tool = ({ label, active, disabled, onClick, children }: ToolProps) => (
  <button
    aria-label={label}
    aria-pressed={active}
    className="rich-editor__tool"
    disabled={disabled}
    onClick={onClick}
    onMouseDown={(event) => event.preventDefault()}
    title={label}
    type="button"
  >
    {children}
  </button>
)

// Ô soạn câu trả lời gọn: chữ đậm, nghiêng, code, khối code, link, danh sách, trích dẫn, bảng, ảnh.
// Gõ kiểu markdown (```, **, -, >) cũng tự thành định dạng. Ảnh chèn bằng nút, dán hoặc kéo thả vào ô.
export const AnswerEditor = ({ editor, mentionPicker }: AnswerEditorProps) => {
  const { t } = useTranslation(['answers', 'topics'])
  const { commands, state } = editor
  const imageInput = useRef<HTMLInputElement>(null)
  const pickImage = (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0]
    event.target.value = ''
    if (file) commands.uploadFile('image', file)
  }
  return (
    <>
    <div className="rich-editor rich-editor--compact">
      <div aria-label={t('editor.label')} className="rich-editor__toolbar" role="toolbar">
        <Tool active={state.isBold} label={t('topics:editor.toolbar.bold')} onClick={commands.toggleBold}><BoldIcon /></Tool>
        <Tool active={state.isItalic} label={t('topics:editor.toolbar.italic')} onClick={commands.toggleItalic}><ItalicIcon /></Tool>
        <Tool active={state.isCode} label={t('editor.inlineCode')} onClick={commands.toggleCode}><InlineCodeIcon /></Tool>
        <Tool active={state.isCodeBlock} label={t('topics:editor.toolbar.codeBlock')} onClick={commands.toggleCodeBlock}><CodeIcon /></Tool>
        {state.isCodeBlock && <CodeLanguageSelect onChange={commands.setCodeLanguage} value={state.codeLanguage} />}
        <span aria-hidden="true" className="rich-editor__divider" />
        <Tool active={state.isLink} label={t('topics:editor.toolbar.link')} onClick={commands.editLink}><LinkIcon /></Tool>
        <Tool active={state.isBulletList} label={t('topics:editor.toolbar.bulletList')} onClick={commands.toggleBulletList}><BulletListIcon /></Tool>
        <Tool active={state.isOrderedList} label={t('topics:editor.toolbar.orderedList')} onClick={commands.toggleOrderedList}><OrderedListIcon /></Tool>
        <Tool active={state.isQuote} label={t('topics:editor.toolbar.quote')} onClick={commands.toggleQuote}><QuoteIcon /></Tool>
        <Tool disabled={state.isTable || state.isCodeBlock} label={t('topics:editor.toolbar.table')} onClick={commands.table.insert}><TableIcon /></Tool>
        <Tool disabled={state.isCodeBlock} label={t('editor.image')} onClick={() => imageInput.current?.click()}><ImageIcon /></Tool>
        <span aria-hidden="true" className="rich-editor__divider" />
        <Tool disabled={!state.canUndo} label={t('topics:editor.toolbar.undo')} onClick={commands.undo}><UndoIcon /></Tool>
        <Tool disabled={!state.canRedo} label={t('topics:editor.toolbar.redo')} onClick={commands.redo}><RedoIcon /></Tool>
      </div>
      <TableTools editor={editor} />
      <div onKeyDownCapture={mentionPicker.handleKeyDown}>
        <EditorContent editor={editor.editor} />
      </div>
      <MentionList picker={mentionPicker} />
      <div className="rich-editor__footer">
        <span>{t('editor.mentionHint')}</span>
        <span>{t('editor.characters', { value: formatNumber(editor.state.characters), max: formatNumber(editor.characterLimit) })}</span>
      </div>
      <LinkDialog link={editor.link} />
      <input accept={getMediaAccept('image')} hidden onChange={pickImage} ref={imageInput} type="file" />
    </div>
    {editor.isUploading && <Typography color="primary" role="status" sx={{ mt: 1 }} variant="body2">{t('topics:editor.uploadingImage')}</Typography>}
    {editor.uploadError && <Typography color="warning" role="status" sx={{ mt: 1 }} variant="body2">{editor.uploadError}</Typography>}
    </>
  )
}
