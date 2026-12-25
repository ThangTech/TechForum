// Đề mục đã lên tới gần mép trên màn hình (cách mép 110px trở lại) thì coi như người đọc đang ở phần đó.
// Bấm mục lục thì đề mục dừng cách mép 93px (scroll-margin-top, đã chừa chỗ cho header), vẫn nằm trên đường này.
export const READING_LINE_PX = 110

export interface HeadingPosition {
  id: string
  // Khoảng cách từ mép trên màn hình tới đề mục (getBoundingClientRect().top).
  top: number
}

export interface VerticalBox {
  top: number
  bottom: number
}

// Đề mục đang đọc là đề mục cuối cùng đã vượt qua đường đọc; chưa tới đề mục đầu tiên thì chưa có.
// Các đề mục được truyền theo thứ tự trong bài.
export const pickActiveHeading = (positions: HeadingPosition[], line = READING_LINE_PX): string | null => {
  let activeId: string | null = null
  for (const position of positions) {
    if (position.top > line) break
    activeId = position.id
  }
  return activeId
}

// Số px cần cuộn danh sách mục lục để dòng đang đọc nằm trọn trong khung; 0 khi đã thấy đủ.
export const listScrollDelta = (list: VerticalBox, item: VerticalBox): number => {
  if (item.top < list.top) return item.top - list.top
  if (item.bottom > list.bottom) return item.bottom - list.bottom
  return 0
}
