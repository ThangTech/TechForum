const ID = '[0-9a-f-]{36}'

// Các đường dẫn mà API gắn vào thông báo: bài (kèm câu trả lời), sửa bài, thành viên và vài trang cố định.
const knownLinks = [
  new RegExp(`^/topics/${ID}(?:#answer-${ID})?$`, 'i'),
  new RegExp(`^/topics/${ID}/edit$`, 'i'),
  new RegExp(`^/members/${ID}$`, 'i'),
  /^\/(?:reports|notifications|admin)$/,
]

// Only links of the site that a notification is known to carry are followed; anything else opens the home page.
// This keeps a bad or old link in the database from sending the member to a strange place.
export const safeNotificationLink = (value: string) => knownLinks.some((pattern) => pattern.test(value)) ? value : '/'
