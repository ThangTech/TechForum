import { useRef, type ChangeEvent, type ReactNode } from 'react'
import type { BlockFormat, useRichTextEditor } from '../hooks/useRichTextEditor'
import { getMediaAccept, type EditorMediaKind } from '../utils/editorMedia'
import { CodeLanguageSelect } from './CodeLanguageSelect'
import {
  BoldIcon, BulletListIcon, CodeIcon, HighlightIcon, ImageIcon, IndentIcon, ItalicIcon, LinkIcon, OrderedListIcon,
  OutdentIcon, QuoteIcon, RedoIcon, RuleIcon, StrikeIcon, TableIcon, TaskListIcon, UnderlineIcon, UndoIcon, VideoIcon,
} from './EditorIcons'
import { useTranslation } from 'react-i18next'

type RichTextEditor = ReturnType<typeof useRichTextEditor>

interface ToolButtonProps {
  label: string
  active?: boolean
  disabled?: boolean
  onClick: () => void
  children: ReactNode
}

const ToolButton = ({ label, active, disabled, onClick, children }: ToolButtonProps) => (
  <button
    aria-label={label}
    aria-pressed={active === undefined ? undefined : active}
    className="rich-editor__tool"
    disabled={disabled}
    onClick={onClick}
    // Giữ vùng chọn trong bài khi bấm nút.
    onMouseDown={(event) => event.preventDefault()}
    title={label}
    type="button"
  >
    {children}
  </button>
)

// Tên hiển thị nằm trong từ điển topics (editor.toolbar.<kiểu>).
const blockFormats: BlockFormat[] = ['paragraph', 'h2', 'h3', 'h4', 'codeBlock']

export const TopicEditorToolbar = ({ editor }: { editor: RichTextEditor }) => {
  const { t } = useTranslation('topics')
  const imageInput = useRef<HTMLInputElement>(null)
  const videoInput = useRef<HTMLInputElement>(null)
  const { commands, state, html } = editor
  // Đang sửa HTML thì chỉ còn nút quay lại trình soạn thảo.
  const locked = html.isOpen

  const pickFile = (kind: EditorMediaKind) => (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0]
    event.target.value = ''
    if (file) commands.uploadFile(kind, file)
  }

  return (
    <div aria-label={t('editor.toolbar.label')} className="rich-editor__toolbar" role="toolbar">
      <select
        aria-label={t('editor.toolbar.blockFormat')}
        className="rich-editor__format"
        disabled={locked}
        onChange={(event) => commands.setBlockFormat(event.target.value as BlockFormat)}
        value={state.blockFormat}
      >
        {blockFormats.map((format) => <option key={format} value={format}>{t(`editor.toolbar.${format}`)}</option>)}
      </select>
      {state.isCodeBlock && !locked && <CodeLanguageSelect onChange={commands.setCodeLanguage} value={state.codeLanguage} />}
      <ToolButton active={state.isBold} disabled={locked} label={t('editor.toolbar.bold')} onClick={commands.toggleBold}><BoldIcon /></ToolButton>
      <ToolButton active={state.isItalic} disabled={locked} label={t('editor.toolbar.italic')} onClick={commands.toggleItalic}><ItalicIcon /></ToolButton>
      <ToolButton active={state.isUnderline} disabled={locked} label={t('editor.toolbar.underline')} onClick={commands.toggleUnderline}><UnderlineIcon /></ToolButton>
      <ToolButton active={state.isStrike} disabled={locked} label={t('editor.toolbar.strike')} onClick={commands.toggleStrike}><StrikeIcon /></ToolButton>
      <ToolButton active={state.isHighlight} disabled={locked} label={t('editor.toolbar.highlight')} onClick={commands.toggleHighlight}><HighlightIcon /></ToolButton>
      <span aria-hidden="true" className="rich-editor__divider" />
      <ToolButton active={state.isOrderedList} disabled={locked} label={t('editor.toolbar.orderedList')} onClick={commands.toggleOrderedList}><OrderedListIcon /></ToolButton>
      <ToolButton active={state.isBulletList} disabled={locked} label={t('editor.toolbar.bulletList')} onClick={commands.toggleBulletList}><BulletListIcon /></ToolButton>
      <ToolButton active={state.isTaskList} disabled={locked} label={t('editor.toolbar.taskList')} onClick={commands.toggleTaskList}><TaskListIcon /></ToolButton>
      <ToolButton disabled={locked || !state.canOutdent} label={t('editor.toolbar.outdent')} onClick={commands.outdent}><OutdentIcon /></ToolButton>
      <ToolButton disabled={locked || !state.canIndent} label={t('editor.toolbar.indent')} onClick={commands.indent}><IndentIcon /></ToolButton>
      <ToolButton active={state.isQuote} disabled={locked} label={t('editor.toolbar.quote')} onClick={commands.toggleQuote}><QuoteIcon /></ToolButton>
      <span aria-hidden="true" className="rich-editor__divider" />
      <ToolButton active={state.isLink} disabled={locked} label={t('editor.toolbar.link')} onClick={commands.editLink}><LinkIcon /></ToolButton>
      <ToolButton disabled={locked} label={t('editor.toolbar.image')} onClick={() => imageInput.current?.click()}><ImageIcon /></ToolButton>
      <ToolButton disabled={locked} label={t('editor.toolbar.video')} onClick={() => videoInput.current?.click()}><VideoIcon /></ToolButton>
      <ToolButton disabled={locked || state.isTable || state.isCodeBlock} label={t('editor.toolbar.table')} onClick={commands.table.insert}><TableIcon /></ToolButton>
      <ToolButton disabled={locked} label={t('editor.toolbar.rule')} onClick={commands.insertRule}><RuleIcon /></ToolButton>
      <ToolButton active={html.isOpen} label={t('editor.toolbar.html')} onClick={html.toggle}><CodeIcon /></ToolButton>
      <span aria-hidden="true" className="rich-editor__divider" />
      <ToolButton disabled={locked || !state.canUndo} label={t('editor.toolbar.undo')} onClick={commands.undo}><UndoIcon /></ToolButton>
      <ToolButton disabled={locked || !state.canRedo} label={t('editor.toolbar.redo')} onClick={commands.redo}><RedoIcon /></ToolButton>
      <input accept={getMediaAccept('image')} hidden onChange={pickFile('image')} ref={imageInput} type="file" />
      <input accept={getMediaAccept('video')} hidden onChange={pickFile('video')} ref={videoInput} type="file" />
    </div>
  )
}
