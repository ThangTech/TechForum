import Highlight from '@tiptap/extension-highlight'
import Image from '@tiptap/extension-image'
import { TaskItem, TaskList } from '@tiptap/extension-list'
import { Table, TableCell, TableHeader, TableRow } from '@tiptap/extension-table'
import { CharacterCount, Placeholder } from '@tiptap/extensions'
import { useEditor, useEditorState, type Editor, type Extensions } from '@tiptap/react'
import StarterKit from '@tiptap/starter-kit'
import { useCallback, useEffect, useRef, useState } from 'react'
import { getActionError } from '../../../shared/hooks/useActionFeedback'
import type { UploadedMedia } from '../../../shared/types/media'
import { uploadEditorMedia } from '../api/editorMedia'
import {
  checkMediaFile, describeTooLongVideo, getMediaKind, MAX_CONTENT_CHARACTERS, MAX_VIDEO_SECONDS, normalizeLinkUrl, readVideoSeconds,
  type EditorMediaKind, type EditorMediaUsage,
} from '../utils/editorMedia'
import { Video } from '../utils/editorVideo'
import { addPlaceholderMeta, findPlaceholder, UploadPlaceholder } from '../utils/uploadPlaceholder'
import i18n from '../../../shared/i18n/i18n'

export type BlockFormat = 'paragraph' | 'h2' | 'h3' | 'h4' | 'codeBlock'

interface RichTextEditorOptions {
  value: string
  onChange: (value: string) => void
  // Bài viết chèn được ảnh và video; câu trả lời chỉ chèn ảnh.
  mediaUsage?: EditorMediaUsage
  initialMedia?: UploadedMedia[]
  onMediaChange?: (media: UploadedMedia[]) => void
  onUploadStateChange?: (isUploading: boolean) => void
  characterLimit?: number
  placeholder?: string
  label?: string
  // Phần mở rộng riêng của nơi dùng, ví dụ nhắc tên trong câu trả lời. Chỉ đọc lúc tạo trình soạn thảo.
  extraExtensions?: Extensions
}

const noMedia: UploadedMedia[] = []
const noExtensions: Extensions = []

interface LinkDraft {
  href: string
  // Đang sửa một link có sẵn (hiện nút "Bỏ link").
  isEditing: boolean
  // Chưa chọn chữ nào: link được chèn kèm chữ hiển thị.
  needsText: boolean
}

const uploadFallback = (kind: 'image' | 'video') =>
  i18n.t(kind === 'image' ? 'topics:editor.uploadImageError' : 'topics:editor.uploadVideoError')

const getBlockFormat = (editor: Editor): BlockFormat => {
  if (editor.isActive('codeBlock')) return 'codeBlock'
  for (const level of [2, 3, 4] as const) {
    if (editor.isActive('heading', { level })) return `h${level}`
  }
  return 'paragraph'
}

const emptyState = {
  blockFormat: 'paragraph' as BlockFormat,
  isBold: false,
  isItalic: false,
  isUnderline: false,
  isStrike: false,
  isOrderedList: false,
  isBulletList: false,
  isQuote: false,
  isLink: false,
  isCode: false,
  isCodeBlock: false,
  isTable: false,
  isHighlight: false,
  isTaskList: false,
  codeLanguage: '',
  canUndo: false,
  canRedo: false,
  canIndent: false,
  canOutdent: false,
  characters: 0,
  words: 0,
}

// Mục của danh sách có ô tích là taskItem, của danh sách thường là listItem: thụt lề phải gọi đúng loại.
const listItemType = (editor: Editor) => (editor.isActive('taskItem') ? 'taskItem' : 'listItem')

// Trạng thái cho thanh công cụ và bộ đếm. Hộp thoại MUI có thể dựng nội dung hai lần, nên editor đầu tiên bị huỷ
// (chưa có schema) mà vẫn được đọc: khi đó trả trạng thái rỗng thay vì làm sập trang.
const readEditorState = (current: Editor | null) => {
  if (!current || current.isDestroyed || !current.schema) return emptyState
  const counter = current.storage.characterCount
  return {
    blockFormat: getBlockFormat(current),
    isBold: current.isActive('bold'),
    isItalic: current.isActive('italic'),
    isUnderline: current.isActive('underline'),
    isStrike: current.isActive('strike'),
    isOrderedList: current.isActive('orderedList'),
    isBulletList: current.isActive('bulletList'),
    isQuote: current.isActive('blockquote'),
    isLink: current.isActive('link'),
    isCode: current.isActive('code'),
    isCodeBlock: current.isActive('codeBlock'),
    isTable: current.isActive('table'),
    isHighlight: current.isActive('highlight'),
    isTaskList: current.isActive('taskList'),
    codeLanguage: current.isActive('codeBlock') ? String(current.getAttributes('codeBlock').language ?? '') : '',
    canUndo: current.can().undo(),
    canRedo: current.can().redo(),
    canIndent: current.can().sinkListItem(listItemType(current)),
    canOutdent: current.can().liftListItem(listItemType(current)),
    characters: counter ? counter.characters() : current.state.doc.textContent.length,
    words: counter ? counter.words() : 0,
  }
}

// Trình soạn thảo bài viết (TipTap): nội dung HTML, tải ảnh/video, link, chế độ sửa HTML và bộ đếm.
export const useRichTextEditor = ({
  value,
  onChange,
  mediaUsage = 'topic',
  initialMedia = noMedia,
  onMediaChange,
  onUploadStateChange,
  characterLimit = MAX_CONTENT_CHARACTERS,
  placeholder = i18n.t('topics:editor.placeholder'),
  label = i18n.t('topics:editor.content'),
  extraExtensions = noExtensions,
}: RichTextEditorOptions) => {
  const [uploadedMedia] = useState(() => new Map(initialMedia.map((media) => [media.link, media])))
  const [uploadError, setUploadError] = useState<string | null>(null)
  // Báo đúng lúc sau khi chèn tệp phải chờ duyệt (video, ảnh máy chưa quét được), thay cho đoạn hướng dẫn dài.
  const [uploadNotice, setUploadNotice] = useState<string | null>(null)
  const [pendingUploadCount, setPendingUploadCount] = useState(0)
  const [htmlDraft, setHtmlDraft] = useState<string | null>(null)
  // Link đang chèn/sửa trong hộp thoại; null là hộp thoại đóng.
  const [linkDraft, setLinkDraft] = useState<LinkDraft | null>(null)
  const allowVideo = mediaUsage === 'topic'

  useEffect(() => {
    onUploadStateChange?.(pendingUploadCount > 0)
  }, [onUploadStateChange, pendingUploadCount])

  // Báo nội dung mới lên form, kèm danh sách media còn nằm trong bài (media đã xoá khỏi bài thì bỏ).
  const reportChange = useCallback((html: string) => {
    const activeMedia: UploadedMedia[] = []
    uploadedMedia.forEach((media, link) => {
      if (html.includes(link)) activeMedia.push(media)
    })
    onMediaChange?.(activeMedia)
    onChange(html)
  }, [onChange, onMediaChange, uploadedMedia])
  // TipTap giữ hàm onUpdate của lần tạo đầu tiên, nên đọc hàm mới nhất qua ref.
  const reportChangeRef = useRef(reportChange)
  useEffect(() => {
    reportChangeRef.current = reportChange
  }, [reportChange])
  const uploadFileRef = useRef<(file: File) => void>(() => undefined)

  const editor = useEditor({
    extensions: [
      StarterKit.configure({
        heading: { levels: [2, 3, 4] },
        link: { openOnClick: false, autolink: true, defaultProtocol: 'https' },
      }),
      // Bảng không kéo đổi độ rộng cột: độ rộng nằm trong style, mà backend bỏ hết style khỏi bài.
      Table.configure({ resizable: false }),
      TableRow,
      TableHeader,
      TableCell,
      // Tô sáng chỉ một màu (thẻ <mark>, không có style), vì backend bỏ hết style.
      Highlight,
      TaskList,
      TaskItem.configure({
        nested: true,
        // Nhãn cho trình đọc màn hình: chỉ lấy chữ của chính mục này, không lấy các mục con.
        a11y: { checkboxLabel: (node, checked) =>
          `${i18n.t(checked ? 'topics:editor.taskDone' : 'topics:editor.taskTodo')}: ${node.firstChild?.textContent || i18n.t('topics:editor.emptyItem')}` },
      }),
      Image,
      ...(allowVideo ? [Video] : []),
      UploadPlaceholder,
      CharacterCount.configure({ limit: characterLimit }),
      Placeholder.configure({ placeholder }),
      ...extraExtensions,
    ],
    content: value,
    editorProps: {
      attributes: {
        class: 'rich-editor__content reading-content',
        role: 'textbox',
        'aria-label': label,
        'aria-multiline': 'true',
      },
      // Kéo thả hoặc dán ảnh/video vào bài thì tải lên luôn, như bấm nút chèn.
      handleDrop: (_view, event) => uploadDroppedFiles(event.dataTransfer?.files, uploadFileRef.current),
      handlePaste: (_view, event) => uploadDroppedFiles(event.clipboardData?.files, uploadFileRef.current),
    },
    onUpdate: ({ editor: current }) => reportChangeRef.current(current.isEmpty ? '' : current.getHTML()),
  })

  const editorState = useEditorState({
    editor,
    selector: ({ editor: current }) => readEditorState(current),
  })
  // Trước giao dịch đầu tiên, trạng thái có thể còn là của editor vừa bị huỷ: đọc lại từ editor hiện tại.
  const state = editorState.characters === 0 && editor && !editor.isDestroyed && editor.schema
    ? readEditorState(editor)
    : editorState

  const uploadFile = useCallback(async (kind: EditorMediaKind, file: File) => {
    const problem = checkMediaFile(kind, file)
    if (problem) {
      setUploadError(problem)
      return
    }
    // Video quá dài thì báo ngay, khỏi chờ tải cả tệp lên rồi mới bị từ chối.
    const seconds = kind === 'video' ? await readVideoSeconds(file) : null
    if (seconds !== null && seconds > MAX_VIDEO_SECONDS) {
      setUploadError(describeTooLongVideo(seconds))
      return
    }
    setUploadError(null)
    setPendingUploadCount((current) => current + 1)
    // Hiện ngay ô xem trước kèm vòng xoay ở chỗ sẽ chèn (sau vùng đang chọn, để không thay mất ảnh vừa chèn).
    const id = crypto.randomUUID()
    const previewUrl = URL.createObjectURL(file)
    editor.view.dispatch(editor.state.tr.setMeta(...addPlaceholderMeta({ add: { id, pos: editor.state.selection.to, previewUrl, kind } })))
    try {
      const media = await uploadEditorMedia(kind, file, mediaUsage)
      uploadedMedia.set(media.link, media)
      const pos = findPlaceholder(editor.state, id) ?? editor.state.selection.to
      const node = kind === 'image' ? { type: 'image', attrs: { src: media.link, alt: '' } } : { type: 'video', attrs: { src: media.link } }
      editor.chain().insertContentAt(pos, node).run()
      if (media.pendingReview) {
        setUploadNotice(kind === 'video'
          ? i18n.t('topics:editor.videoReview')
          : i18n.t('topics:editor.imageReview'))
      }
    } catch (requestError) {
      setUploadError(getActionError(requestError, uploadFallback(kind)))
    } finally {
      if (!editor.isDestroyed) editor.view.dispatch(editor.state.tr.setMeta(...addPlaceholderMeta({ remove: { id } })))
      URL.revokeObjectURL(previewUrl)
      setPendingUploadCount((current) => Math.max(0, current - 1))
    }
  }, [editor, mediaUsage, uploadedMedia])

  useEffect(() => {
    uploadFileRef.current = (file) => {
      const kind = getMediaKind(file)
      if (kind === 'video' && !allowVideo) setUploadError(i18n.t('topics:editor.answerNoVideo'))
      else if (kind) void uploadFile(kind, file)
    }
  }, [allowVideo, uploadFile])

  const setBlockFormat = (format: BlockFormat) => {
    const chain = editor.chain().focus()
    if (format === 'paragraph') chain.setParagraph().run()
    else if (format === 'codeBlock') chain.setCodeBlock().run()
    else chain.setHeading({ level: Number(format.slice(1)) as 2 | 3 | 4 }).run()
  }

  // Link: mở hộp thoại. Chưa chọn chữ nào thì hỏi thêm chữ hiển thị.
  const editLink = () => {
    const current = editor.getAttributes('link').href as string | undefined
    setLinkDraft({
      href: current ?? '',
      isEditing: Boolean(current),
      needsText: editor.state.selection.empty && !editor.isActive('link'),
    })
  }

  const removeLink = () => {
    setLinkDraft(null)
    editor.chain().focus().extendMarkRange('link').unsetLink().run()
  }

  // Trả câu báo lỗi để hộp thoại hiện, hoặc null khi đã chèn xong. Địa chỉ trống là bỏ link.
  const applyLink = (input: string, text: string): string | null => {
    if (input.trim() === '') {
      removeLink()
      return null
    }
    const href = normalizeLinkUrl(input)
    if (!href) return i18n.t('topics:editor.linkInvalid')
    const needsText = linkDraft?.needsText ?? false
    setLinkDraft(null)
    if (needsText) {
      editor.chain().focus().insertContent({ type: 'text', text: text.trim() || href, marks: [{ type: 'link', attrs: { href } }] }).run()
      return null
    }
    editor.chain().focus().extendMarkRange('link').setLink({ href }).run()
    return null
  }

  const cancelLink = () => {
    setLinkDraft(null)
    editor.commands.focus()
  }

  // Chế độ HTML: sửa thẳng mã HTML, thoát ra thì nạp lại vào trình soạn thảo.
  const toggleHtmlMode = () => {
    if (htmlDraft === null) {
      setHtmlDraft(editor.isEmpty ? '' : editor.getHTML())
      return
    }
    editor.commands.setContent(htmlDraft, { emitUpdate: true })
    setHtmlDraft(null)
  }

  return {
    editor,
    state,
    commands: {
      toggleBold: () => editor.chain().focus().toggleBold().run(),
      toggleItalic: () => editor.chain().focus().toggleItalic().run(),
      toggleUnderline: () => editor.chain().focus().toggleUnderline().run(),
      toggleStrike: () => editor.chain().focus().toggleStrike().run(),
      toggleOrderedList: () => editor.chain().focus().toggleOrderedList().run(),
      toggleBulletList: () => editor.chain().focus().toggleBulletList().run(),
      toggleQuote: () => editor.chain().focus().toggleBlockquote().run(),
      insertRule: () => editor.chain().focus().setHorizontalRule().run(),
      toggleCode: () => editor.chain().focus().toggleCode().run(),
      toggleCodeBlock: () => editor.chain().focus().toggleCodeBlock().run(),
      toggleHighlight: () => editor.chain().focus().toggleHighlight().run(),
      toggleTaskList: () => editor.chain().focus().toggleTaskList().run(),
      undo: () => editor.chain().focus().undo().run(),
      redo: () => editor.chain().focus().redo().run(),
      indent: () => editor.chain().focus().sinkListItem(listItemType(editor)).run(),
      outdent: () => editor.chain().focus().liftListItem(listItemType(editor)).run(),
      // Ngôn ngữ của khối code đang chọn; chuỗi rỗng là để trang tự nhận diện.
      setCodeLanguage: (language: string) =>
        editor.chain().focus().updateAttributes('codeBlock', { language: language || null }).run(),
      // Bảng mới có 3 hàng, 3 cột, hàng đầu là tiêu đề.
      table: {
        insert: () => editor.chain().focus().insertTable({ rows: 3, cols: 3, withHeaderRow: true }).run(),
        addRow: () => editor.chain().focus().addRowAfter().run(),
        addColumn: () => editor.chain().focus().addColumnAfter().run(),
        deleteRow: () => editor.chain().focus().deleteRow().run(),
        deleteColumn: () => editor.chain().focus().deleteColumn().run(),
        toggleHeaderRow: () => editor.chain().focus().toggleHeaderRow().run(),
        remove: () => editor.chain().focus().deleteTable().run(),
      },
      // Gửi xong thì làm trống ô để viết câu tiếp theo.
      clear: () => editor.commands.clearContent(true),
      setBlockFormat,
      editLink,
      uploadFile: (kind: EditorMediaKind, file: File) => void uploadFile(kind, file),
    },
    html: { isOpen: htmlDraft !== null, draft: htmlDraft ?? '', setDraft: setHtmlDraft, toggle: toggleHtmlMode },
    link: { draft: linkDraft, apply: applyLink, remove: removeLink, cancel: cancelLink },
    characterLimit,
    isUploading: pendingUploadCount > 0,
    uploadError,
    uploadNotice,
  }
}

// Trả true khi đã nhận tệp (TipTap không xử lý tiếp), false để TipTap dán/thả như bình thường.
const uploadDroppedFiles = (files: FileList | undefined, upload: (file: File) => void): boolean => {
  const mediaFiles = Array.from(files ?? []).filter((file) => getMediaKind(file) !== null)
  if (mediaFiles.length === 0) return false
  mediaFiles.forEach(upload)
  return true
}
