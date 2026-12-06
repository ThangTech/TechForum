// Nút "Đổi" xem lần lượt từng nhóm gợi ý; hết nhóm cuối thì quay lại nhóm đầu.
export const pickSuggestionGroup = <T>(items: readonly T[], round: number, groupSize: number): T[] => {
  const groupCount = Math.ceil(items.length / groupSize)
  if (groupCount === 0) return []
  const start = (round % groupCount) * groupSize
  return items.slice(start, start + groupSize)
}
