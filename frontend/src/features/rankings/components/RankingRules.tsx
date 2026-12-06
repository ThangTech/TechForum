// Cách tính điểm, viết lại cho người đọc; phải khớp RankingRules ở backend.
export const RankingRules = () => (
  <section aria-labelledby="ranking-rules-title" className="ranking-card ranking-rules">
    <h2 id="ranking-rules-title">Cách tính độ hot</h2>
    <ul>
      <li><span>Một lượt đọc</span><strong>1 điểm</strong></li>
      <li><span>Một câu trả lời, bình luận</span><strong>5 điểm</strong></li>
      <li><span>Một bình chọn tốt</span><strong>10 điểm</strong></li>
      <li><span>Một lượt lưu bài</span><strong>10 điểm</strong></li>
    </ul>
    <p>
      Chỉ tính hoạt động trong khoảng thời gian đã chọn. Tác giả tự trả lời hay tự lưu bài mình thì không được cộng; mỗi người
      chỉ tính một lượt đọc mỗi ngày. Điểm tác giả là tổng độ hot các bài của họ, cộng 10 điểm cho mỗi bình chọn tốt trên câu trả lời.
    </p>
  </section>
)
