import i18n from '../shared/i18n/i18n'

// Kiểm thử chạy bằng tiếng Việt, ngôn ngữ mặc định của trang, dù máy chạy test dùng ngôn ngữ nào.
await i18n.changeLanguage('vi')
