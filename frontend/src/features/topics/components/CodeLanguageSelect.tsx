// Ngôn ngữ cho khối code, trùng tên với các ngôn ngữ trang đã nạp để tô màu (utils/codeHighlight.ts).
const languages = [
  { value: '', label: 'Tự nhận diện' },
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
export const CodeLanguageSelect = ({ value, onChange }: CodeLanguageSelectProps) => (
  <select
    aria-label="Ngôn ngữ của khối code"
    className="rich-editor__format"
    onChange={(event) => onChange(event.target.value)}
    value={languages.some((language) => language.value === value) ? value : ''}
  >
    {languages.map((language) => <option key={language.value} value={language.value}>{language.label}</option>)}
  </select>
)
