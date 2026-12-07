import { useTranslation } from 'react-i18next'

// Ngôn ngữ cho khối code, trùng tên với các ngôn ngữ trang đã nạp để tô màu (utils/codeHighlight.ts).
const languages = [
  // Chữ của lựa chọn trống lấy từ từ điển (editor.autoDetect).
  { value: '', label: '' },
  { value: 'csharp', label: 'C#' },
  { value: 'javascript', label: 'JavaScript' },
  { value: 'typescript', label: 'TypeScript' },
  { value: 'python', label: 'Python' },
  { value: 'java', label: 'Java' },
  { value: 'sql', label: 'SQL' },
  { value: 'xml', label: 'HTML / XML' },
  { value: 'css', label: 'CSS' },
  { value: 'json', label: 'JSON' },
  { value: 'bash', label: 'Bash / Shell' },
]

interface CodeLanguageSelectProps {
  value: string
  onChange: (language: string) => void
}

// Chỉ hiện khi con trỏ nằm trong khối code.
export const CodeLanguageSelect = ({ value, onChange }: CodeLanguageSelectProps) => {
  const { t } = useTranslation('topics')
  return (
    <select
      aria-label={t('editor.codeLanguage')}
      className="rich-editor__format"
      onChange={(event) => onChange(event.target.value)}
      value={languages.some((language) => language.value === value) ? value : ''}
    >
      {languages.map((language) => <option key={language.value} value={language.value}>{language.label || t('editor.autoDetect')}</option>)}
    </select>
  )
}
