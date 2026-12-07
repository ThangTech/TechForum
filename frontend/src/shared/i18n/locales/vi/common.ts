// Câu chữ của các thành phần dùng chung (shared/): lỗi, phân trang, hộp thoại xác nhận, trang không tìm thấy.
export const viCommon = {
  errors: {
    timeout: 'Máy chủ phản hồi quá lâu. Vui lòng thử lại sau ít phút.',
    network: 'Không thể kết nối tới TechForum. Vui lòng thử lại.',
    unknown: 'Đã xảy ra lỗi không xác định.',
    uploadInvalid: 'API upload trả về dữ liệu không hợp lệ.',
    uploadShape: 'API upload trả về dữ liệu không đúng định dạng.',
    otherStatus: 'API trả về mã lỗi {{status}}.',
    status: {
      '400': 'Dữ liệu gửi lên chưa hợp lệ. Vui lòng kiểm tra lại.',
      '401': 'Bạn cần đăng nhập để thực hiện thao tác này.',
      '403': 'Bạn không có quyền thực hiện thao tác này.',
      '404': 'Không tìm thấy nội dung.',
      '405': 'Thao tác này không được hỗ trợ.',
      '409': 'Dữ liệu bị xung đột. Vui lòng tải lại trang rồi thử lại.',
      '413': 'Dữ liệu gửi lên quá lớn.',
      '415': 'Định dạng dữ liệu gửi lên không được hỗ trợ.',
      '422': 'Dữ liệu gửi lên chưa hợp lệ. Vui lòng kiểm tra lại.',
      '429': 'Bạn gửi quá nhiều yêu cầu. Vui lòng thử lại sau.',
      '500': 'Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.',
      '502': 'Máy chủ chưa phản hồi. Vui lòng thử lại sau.',
      '503': 'Máy chủ đang bận. Vui lòng thử lại sau.',
      '504': 'Máy chủ phản hồi quá chậm. Vui lòng thử lại sau.',
    },
  },
  errorBoundary: {
    title: 'Không thể hiển thị trang này',
    description: 'Giao diện gặp lỗi ngoài dự kiến. Bạn có thể tải lại trang để thử lại.',
    reload: 'Tải lại trang',
  },
  notFound: {
    title: 'Không tìm thấy trang',
    description: 'Đường dẫn có thể đã sai, hoặc nội dung đã bị xóa hay không còn công khai.',
    home: 'Về trang chủ',
    search: 'Tìm nội dung',
  },
  breadcrumbs: 'Đường dẫn trang',
  pager: {
    previous: 'Trang trước',
    next: 'Trang sau',
    position: 'Trang {{page}}/{{totalPages}}',
  },
  retry: 'Thử lại',
  confirm: {
    cancel: 'Hủy',
    deleting: 'Đang xóa…',
  },
  discard: {
    title: 'Bỏ nội dung đang nhập?',
    description: 'Những gì bạn đã nhập sẽ không được lưu.',
    keepTyping: 'Tiếp tục nhập',
    discard: 'Bỏ nội dung',
  },
  time: {
    justNow: 'vừa xong',
  },
  compact: {
    thousand: 'k',
    million: 'tr',
  },
}
