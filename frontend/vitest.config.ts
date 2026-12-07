import { defineConfig } from 'vitest/config'

export default defineConfig({
  test: {
    environment: 'node',
    // Every test is in src/__tests__, in the same sub-folder as the code it checks (src/api/x.ts -> src/__tests__/api/x.test.ts).
    include: ['src/__tests__/**/*.test.ts'],
    // Khởi tạo i18n (tiếng Việt) trước mọi test, vì code dùng chung lấy câu chữ từ từ điển.
    setupFiles: ['src/__tests__/setup.ts'],
  },
})
