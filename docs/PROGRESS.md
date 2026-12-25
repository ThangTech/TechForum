# Tiến độ phát triển TechForum

Cập nhật: 2026-12-20

Tài liệu này chỉ đánh dấu một mục **đạt** khi đã có bằng chứng build, kiểm thử tự
động hoặc kiểm thử tích hợp phù hợp. Số phần trăm không được suy ra từ số màn hình.

## Cấm đăng bài, thông báo realtime, hiệu ứng — 2026-12-20

- [x] Quản trị viên cấm một thành viên đăng bài có thời hạn và lý do; xem lịch sử phạt; thành viên thấy thanh báo đầu trang.
- [x] Thông báo khi có bình chọn tốt; gộp bình chọn, câu trả lời và người theo dõi ("A và 3 người khác...").
- [x] Thông báo hiện ngay qua SignalR; hộp thư thả xuống từ chuông, lọc chưa đọc, đọc tất cả.
- [x] Hiệu ứng Motion cho bình chọn, câu trả lời, bảng xếp hạng và chuông; tắt khi máy bật "giảm chuyển động".
- [x] Gợi ý câu hỏi tương tự khi đặt câu hỏi.
- [x] Nhắc tên thành viên bằng @ trong câu trả lời, người được nhắc nhận thông báo ngay.
- [x] Header ẩn khi kéo xuống, hiện lại khi kéo lên.
- [x] Trợ lý AI trong trang đọc bài (Gemini): tóm tắt, hỏi đáp về bài, giải thích code; có giới hạn lượt.
- [ ] Thử realtime trên bản production: cần đặt `VITE_HUB_BASE_URL` trên Vercel (xem `DEPLOY.md`).

## Giảm vCore của Azure SQL — 2026-12-02

- [x] Phiên đăng nhập gia hạn khi cần, không theo hẹn giờ 15 phút (tab để mở không giữ database thức).
- [x] Bộ nhớ đệm 10 phút cho API công khai với khách và bot, xóa ngay khi có thao tác ghi.
- [x] Lượt xem ghi gộp khi database đang thức; việc dọn dẹp chỉ chạy khi database đang thức sẵn.
- [x] `robots.txt` chặn bot thu thập dữ liệu huấn luyện AI.

## Duyệt video và lưu 720p — 2026-11-29

- [x] Bài mới có video chờ duyệt cả bài (như YouTube, Reddit): chỉ tác giả thấy, duyệt video cuối thì bài lên,
      gỡ thì bài về bản nháp. Video thêm vào bài đã đăng chỉ hiện với người khác khi được duyệt.
- [x] Trang quản trị "Duyệt media": xem video, duyệt hoặc gỡ (có lý do), ghi nhật ký và báo người đăng.
- [x] Cloudinary thu video về tối đa 720p khi nhận và chỉ lưu bản này.
- [x] Ảnh trong bài mà máy chưa quét được (Gemini hết lượt, lỗi) chờ duyệt như video thay vì bị từ chối.
- [x] Quét tự động bằng Gemini: ảnh khi add-on Cloudinary hết lượt (quét ngay khi tải lên), video sau khi bài được
      đăng (chạy ngầm trên bản 360p; chắc an toàn thì tự duyệt, chắc vi phạm thì tự gỡ, còn lại cho quản trị viên).

## Giới hạn đăng bài và tải tệp — 2026-11-29

- [x] Tài khoản mới (dưới 7 ngày và dưới 10 điểm danh tiếng): 5 bài/ngày, 5 ảnh hoặc video mỗi bài,
      20 ảnh và video/ngày, trong đó 3 video. Tài khoản khác: 100 tệp/ngày, 10 video/ngày.
- [x] Video tối đa 20 MB và 2 phút (trình duyệt báo trước, API kiểm tra lại bằng thời lượng Cloudinary trả về).
- [x] Hết lượt trả 429 kèm thời gian chờ; số liệu chỉnh được trong `ContentLimits`.

## Gộp đánh giá vào bình chọn, thanh hành động dọc — 2026-11-28

- [x] Bỏ "Sao hữu ích" của bài và "hữu ích" của câu trả lời; chỉ còn bình chọn ▲▼ (giữ ▼ cho hỏi đáp).
- [x] Migration `MoveStarsIntoVotes` chuyển sao và "hữu ích" cũ thành bình chọn tốt (trừ khi người đó đã
      bình chọn), cộng điểm bài/câu trả lời và danh tiếng tác giả.
- [x] Nổi bật tuần tính bình chọn tốt trong 7 ngày thay cho sao; hồ sơ hiện số bình chọn tốt nhận được,
      danh hiệu "Nội dung hữu ích" từ 10 bình chọn tốt.
- [x] Thanh hành động dọc, dính khi cuộn (▲ điểm ▼, thảo luận, lưu bài hình ngôi sao, chia sẻ, báo cáo);
      trên điện thoại là thanh ngang dính đáy màn hình. `/starred` chuyển sang `/saved`.

## Bảng tin, trải nghiệm đọc và câu trả lời hữu ích — 2026-10-21

- [x] Ba tab bảng tin: mới nhất, tác giả đang theo dõi và nổi bật tuần.
  API theo dõi kiểm tra phiên; bộ lọc/URL/phân trang được giữ đồng bộ.
  Xếp hạng tuần dùng tương tác thật 7 ngày, loại tự tương tác và dữ liệu tương lai.
- [x] Mục lục H2/H3 có liên kết trực tiếp, tiêu đề trùng tên có ID riêng;
  sidebar desktop và mục lục thu gọn mobile. Thêm thời gian đọc ước tính,
  ngày cập nhật và kiểu chữ/khung vuông dễ đọc.
- [x] Tối đa bốn nội dung liên quan từ SQL, ưu tiên thẻ chung/chuyên mục;
  không lộ nguồn hoặc ứng viên là nháp, ẩn, xóa.
- [x] Bình chọn hữu ích từng câu trả lời, mỗi người một lượt, không tự bình chọn;
  PUT/DELETE idempotent, khóa duy nhất ở SQL. Trạng thái cá nhân không lẫn giữa
  người xem; bình chọn độc lập với đáp án tác giả chấp nhận.
- [x] Sắp xếp phản hồi cũ nhất/hữu ích nhất; liên kết `aroundAnswerId` tìm
  đúng trang trong cả hai cách. Trạng thái bình chọn giữ sau tải lại.
- [x] Đồng bộ quy tắc cha còn công khai cho phản hồi con: số đếm, hoạt động,
  hồ sơ, dashboard và báo cáo cá nhân không dẫn tới phản hồi không thể xem.
- [x] Migration `20261021022005_AddAnswerHelpfulVotes` đã áp dụng ở SQL Server
  local; EF xác nhận không còn thay đổi model thiếu migration.

Kiểm chứng: `dotnet test backend.Tests/TechForum.Api.Tests.csproj --no-restore`
đạt **130 test**; frontend `npm test` đạt **23 test**, `npm run lint` đạt.
`npm run build -- --outDir dist/verify-member-ready` đạt TypeScript + Vite.
Dùng outDir riêng do lỗi quyền dọn `dist` cũ đã ghi nhận trước đó; cảnh báo
bundle lớn vẫn còn, không thay đổi quyền file hoặc xóa cưỡng bức.

CSDL kiểm thử riêng: 29 kiểm tra SQL chuyên biệt về bình chọn, thứ tự, liên kết,
quyền và cạnh tranh hai DbContext đạt; 31 kiểm tra SQL tích hợp số đếm/ẩn/xóa
cha, liên kết và tổng hợp đạt rồi rollback. 39 kiểm tra HTTP đạt với cookie
thật: bảng tin theo dõi, bộ lọc, thứ hạng tuần, related, CSRF, bình chọn lặp,
tự bình chọn, quyền riêng tư và đáp án được chấp nhận.

Trình duyệt bản production đã xác nhận khách/hai tài khoản: đăng nhập giữ cả
liên kết câu trả lời, theo dõi tác giả làm bảng tin có bài, bảng tin rỗng riêng,
mục lục trùng tên/cuộn/focus/tải liên kết trực tiếp, bài không có đề mục,
bấm nội dung liên quan, bình chọn rồi tải lại, đổi thứ tự và tự tìm trang sau.
320px, 390px và desktop không tràn ngang; không có lỗi console trong phiên
production. Ảnh kiểm thử đánh dấu dữ liệu `[QA]` được lưu ngoài repo.
CSDL QA và tệp chứa thông tin đăng nhập đã xóa; đã đăng xuất phiên trình duyệt,
đóng tab tạm và dừng frontend/backend kiểm thử.

Series bài viết và bộ sưu tập lưu riêng vẫn là ý tưởng mở rộng, chưa triển khai
trong đợt này. Các mục bên dưới giữ bằng chứng của những đợt trước.

## Nâng cấp quản trị và chiều sâu nghiệp vụ — 2026-10-21

- [x] Bố cục quản trị riêng, sidebar 7 mục, menu mobile, breadcrumb, các bảng
  nội dung/báo cáo/tài khoản/chuyên mục/thẻ và nhật ký riêng. Khung vuông/bo nhẹ.
- [x] Dashboard dùng SQL thật, chọn khoảng ngày theo Việt Nam, chuỗi ngày có
  giá trị 0, phân bố chuyên mục và ba trạng thái hỏi đáp không trùng nhau.
  Tổng hiện tại, đóng góp trong kỳ và hàng đợi báo cáo được phân biệt rõ.
- [x] Xem trước nội dung quản trị được sanitize; bộ lọc công khai tách bản nháp.
  Nhật ký lọc theo quản trị viên, thao tác, từ khóa và thời gian.
- [x] Khóa tài khoản có lý do/thời hạn, bộ lọc vai trò/trạng thái, bảo vệ tài
  khoản quản trị; không để lý do khóa hết hạn lẫn sang khóa do đăng nhập sai.
- [x] Báo cáo của tôi, phản hồi kết quả cho người báo cáo và giải thích kiểm
  duyệt cho tác giả. Quyết định/nhật ký/thông báo lưu nguyên tử; chống thao tác lặp.
- [x] Bộ lọc câu hỏi chưa trả lời/có trả lời chưa giải quyết/đã giải quyết.
- [x] Khôi phục mật khẩu bằng Identity + MailKit: token 30 phút, một lần dùng,
  vô hiệu cookie cũ, giữ khóa kiểm duyệt, URL tin cậy, CSRF và giới hạn riêng
  cho gửi thư/đặt mật khẩu. Không trả token trong response hoặc log.

Kiểm chứng đợt này: backend 98 test đạt; frontend 15 test và lint đạt; build
production đạt ở thư mục kiểm chứng riêng. 36 kiểm tra SQL dashboard/bộ lọc
được rollback và xác nhận sạch; 19 kiểm tra SQL kiểm duyệt trên CSDL QA riêng
đạt; 23 kiểm tra HTTP + SMTP local đạt cùng kiểm tra giới hạn yêu cầu độc lập.
Trình duyệt đã kiểm tra khách, hai thành viên và quản trị viên: dashboard,
khoảng ngày rỗng, preview/ẩn bài, kết quả báo cáo, thông báo tác giả, hạn khóa,
tạo chuyên mục, lọc nhật ký, hỏi đáp và lỗi khôi phục. Kiểm tra quản trị tại
320px, 390px và desktop không có tràn ngang toàn trang.
Đã tải thành công dữ liệu của cả 7 trang quản trị từ bản build production,
không có thông báo lỗi trên trang hoặc lỗi console. CSDL QA, thông tin đăng
nhập và token kiểm thử đã được xóa; frontend/backend/SMTP thử đã dừng.

Gửi email tới hộp thư bên ngoài chưa kiểm chứng vì chưa có cấu hình SMTP thật.
Build mặc định hiện gặp lỗi quyền xóa file cũ trong `dist`; không sửa ACL hoặc
xóa cưỡng bức dữ liệu. Cảnh báo bundle Froala lớn vẫn còn. Lịch sử phiên bản
nội dung là phần mở rộng sau, chưa nằm trong đợt triển khai này. Các ghi chú
kiểm chứng cũ bên dưới được giữ để tra cứu lịch sử.

## P0 — Audit hiện trạng

### Đã xác nhận

- [x] Repository dùng React 19.2 + TypeScript 6 + Vite 8 ở frontend.
- [x] Backend dùng ASP.NET Core 9, EF Core 9.0.9 và SQL Server.
- [x] Luồng chuyên mục hiện tại là Controller → Service → Repository → DbContext.
- [x] Migration `InitialCategories` tạo bảng `Categories` và unique index cho slug.
- [x] API công khai `GET /api/categories` đã có.
- [x] Frontend M1 gọi API chuyên mục thật, có loading/empty/error/retry.
- [x] Baseline ngày 2026-10-03: backend build sạch; frontend lint và build sạch.
- [x] Branch `master` đồng bộ `origin/master` trước khi bắt đầu P1.

### Chưa có

- [x] Backend có 37 test service/middleware; frontend có 10 test Vitest cho `returnUrl`,
  CSRF/API client và Problem Details.
- [x] Xác thực, phân quyền, phiên và tài khoản bị khóa.
- [x] Bài viết/câu hỏi, thẻ, tìm kiếm, phân trang, tạo/sửa và hồ sơ công khai.
- [x] Soạn thảo, upload media và làm sạch HTML.
- [x] Thảo luận cấp một, câu trả lời được chấp nhận và khóa thảo luận.
- [x] Sao hữu ích, lưu bài, chia sẻ và quy tắc lượt xem.
- [x] Báo cáo, kiểm duyệt, quản trị tài khoản, nhật ký và thống kê.
- [x] Hồ sơ công khai/tài khoản, thông báo cần thiết, tùy chỉnh và tour hướng dẫn.

### File chưa theo dõi thuộc người dùng

- `RULE.md`: hướng dẫn dự án, không tự stage nếu chưa được yêu cầu.
- `backend/TechForum.Api.sln`: solution local, chưa xác định có muốn commit.
- `backend/WeatherForecast.cs`: file demo chưa dùng, không tự xóa.

## Kế hoạch và tiêu chí nghiệm thu

### P1 — Auth và nền UI

1. **Backend đăng ký/đăng nhập/phiên/đăng xuất**
   - [x] Email duy nhất, mật khẩu được hash bởi ASP.NET Core Identity.
   - [x] Đăng ký không nhận role từ client và luôn tạo thành viên.
   - [x] Cookie phiên HttpOnly; API chỉ trả email cho chính tài khoản đang xác thực.
   - [x] `GET /api/auth/me` phản ánh phiên thật; logout làm phiên hết hiệu lực.
   - [x] Tài khoản bị khóa không tiếp tục gọi API riêng tư bằng cookie cũ.
   - [x] Có migration, 4 test service và request thật qua SQL Server.

2. **Frontend xác thực và bảo vệ route**
   - [x] Router, Auth context/service và API client dùng chung.
   - [x] Login/register dùng `background.png`, responsive, tiếng Việt.
   - [x] Loading, validation, lỗi API và chống submit lặp.
   - [x] `returnUrl` chỉ chấp nhận đường dẫn nội bộ; không tự gửi lại thao tác ghi.
   - [x] Modal yêu cầu đăng nhập dùng chung có Đăng nhập, Đăng ký, Để sau.
   - [x] Header phân biệt khách/thành viên bằng dữ liệu phiên thật.
   - [x] Menu tài khoản Astryx có Trang tài khoản, Nội dung của tôi, Viết nội
     dung và Đăng xuất; mọi mục đều có hành vi thật và menu được lazy-load.

3. **Astryx thử nghiệm trước khi áp dụng rộng**
   - [x] Core/theme/peer dependency tương thích React và build Vite.
   - [x] Dùng Button, TextInput, CheckboxInput và Dialog thật trong P1.
   - [x] Không đoán prop: đọc tài liệu CLI của phiên bản 0.6.5 đã cài.

### P2 — Nội dung công khai

- [x] Thẻ công khai có migration, seed development và endpoint danh sách/chi tiết.
- [x] Backend danh sách/chi tiết chủ đề công khai có phân trang và lọc loại,
  chuyên mục, thẻ, từ khóa.
- [x] Frontend có danh sách Bài viết/Hỏi đáp, chi tiết, loading, empty, error,
  retry; dùng contract thật, Tailwind và arrow function.
- [x] Tìm kiếm giữ từ khóa, bộ lọc và trang trên URL.
- [x] Chi tiết nội dung chỉ trả nội dung công khai.
- [x] Hồ sơ tác giả công khai không trả email, có tổng nội dung công khai và
  tối đa 5 nội dung gần nhất.
- [x] Sidebar câu hỏi mới/nhiều trả lời dùng dữ liệu thật; nhóm nhiều phản hồi
  ghi rõ chu kỳ 30 ngày và chỉ đếm câu trả lời công khai.

### P3 — Soạn và quản lý nội dung

- [x] Froala React 5.4.0 tương thích cách tích hợp functional component theo tài
  liệu chính thức; repo chưa có activation key nên chỉ được dùng chế độ đánh giá
  có attribution cho tới khi chủ dự án cung cấp license.
- [x] Backend cho thành viên đọc chi tiết riêng, sửa và xóa mềm nội dung của
  mình; sai ownership trả 404. Frontend có route chỉnh sửa dùng lại form/editor,
  nút xóa với dialog xác nhận và tải lại danh sách từ backend.
- [x] Upload media có ownership trong CSDL, endpoint xóa file chưa dùng và tác vụ
  nền dọn file mồ côi quá hạn theo cấu hình.
- [x] Backend có `ContentSanitizer` allowlist hẹp và test loại script, event
  handler, URI `javascript:`/`data:`; API gọi sanitizer trước khi lưu nội dung.
- [x] Bảng trong bài viết và câu trả lời: sanitizer nhận `table`, `colgroup`, `col`, `thead`, `tbody`, `tr`, `th`,
  `td` cùng `colspan`/`rowspan`, vẫn bỏ `style` và thuộc tính sự kiện; bảng cuộn ngang trên điện thoại.
- [x] Trình soạn thảo có tô sáng, danh sách có ô tích, thụt lề, hoàn tác/làm lại, chọn ngôn ngữ khối code và hộp
  thoại chèn link. Sanitizer nhận thêm `mark`, `div`, `data-type`, `data-checked` nhưng không nhận `input`/`label`.
  Khối code đổi màu theo giao diện sáng/tối; `RichHtml` giữ nguyên object HTML để màu code không bị mất khi vẽ lại.
- [x] Trang đọc bài có cột phải: thẻ tác giả, mục lục, bài liên quan (API trả thêm lượt xem và điểm, 5 bài).
  Cuối bài là danh sách gọn "Có thể bạn quan tâm" có nút Xem thêm. Bỏ dòng mẹo khó hiểu ở ô trả lời.
- [x] Câu trả lời chèn được ảnh (nút, dán, kéo thả), không có video. Ảnh phải quét xong mới chèn (không chờ duyệt),
  gắn với câu trả lời qua `MediaAssets.AnswerId` (migration `AddAnswerImages`). Tài khoản mới tối đa 5 ảnh, mọi tài
  khoản tối đa 20 ảnh một câu trả lời; giới hạn 100 tệp mỗi ngày dùng chung với bài viết.
- [x] Menu Viết có thêm mục Bản nháp. "Nội dung của tôi" có tab Tất cả / Đã đăng / Chờ duyệt / Bản nháp
  (`GET /api/topics/mine?status=draft|published|pending`).
- [x] Thành viên có thể tạo bản nháp hoặc xuất bản bài viết/câu hỏi qua API;
  backend tự lấy tác giả từ phiên, kiểm tra chuyên mục/thẻ và làm sạch HTML.
- [x] Sanitizer chỉ cho phép media từ URL nội bộ `/media/images` và
  `/media/videos`; API đồng thời đối
  chiếu `mediaIds` với ownership trước khi gắn vào chủ đề.
- [x] Endpoint ảnh/video có auth+CSRF, giới hạn cấu hình, kiểm tra MIME và magic
  bytes, tên GUID, thư mục ignore Git và static response `nosniff`.
- [x] Frontend có route riêng tư `/viet-bai`, tải chuyên mục/thẻ thật, hỗ trợ lưu
  nháp/xuất bản và hiển thị lỗi field từ API; Froala được lazy-load để không làm
  tăng bundle trang công khai.
- [x] Froala tải ảnh/video vào API thật với cookie + CSRF, theo dõi media ID,
  đổi URL tuyệt đối về `path` nội bộ trước khi lưu và bỏ media khỏi bài qua
  endpoint xóa; file bị bỏ dở vẫn có tác vụ dọn nền.
- [x] `GET /api/topics/mine` và route riêng tư `/noi-dung-cua-toi` phân trang,
  tìm kiếm/lọc loại trên URL; hiển thị bản nháp, trạng thái ẩn và khóa thảo luận.

### P4 — Thảo luận và tương tác

- [x] Trả lời và phản hồi tối đa hai cấp, sửa/xóa phản hồi của mình, khóa thảo
  luận và accepted answer đúng quyền; chỉ câu trả lời cấp một được chấp nhận,
  xóa accepted answer tự bỏ liên kết.
- [x] Một sao hữu ích và một bookmark hiện hành cho mỗi tài khoản/chủ đề.
- [x] Chia sẻ chỉ tăng sau Web Share/copy thành công và yêu cầu đăng nhập; lượt
  xem chống đếm lặp theo khách/tài khoản trong một ngày UTC.
- [x] Trang Thảo luận chỉ lấy chủ đề có phản hồi công khai và sắp theo hoạt động
  phản hồi gần nhất; vẫn dùng hai loại nội dung Bài viết/Câu hỏi.

### P5 — Quản trị

- [x] API và route riêng cho Admin; kiểm tra quyền ở server.
- [x] Tạo/sửa/ngừng sử dụng chuyên mục và thẻ có quy tắc dữ liệu tham chiếu.
- [x] Ẩn/khôi phục, khóa/mở, ghim/bỏ ghim, chuyển chuyên mục.
- [x] Xử lý báo cáo một lần, có lý do/người/thời điểm.
- [x] Khóa/mở tài khoản, ngăn tự khóa và middleware vô hiệu phiên cũ.
- [x] Thống kê từ CSDL và nhật ký kiểm duyệt nội dung, thay đổi chuyên mục/thẻ,
  khóa/mở tài khoản với quản trị viên, trạng thái trước/sau và lý do hệ thống.

### P6 — Hoàn thiện trải nghiệm

- [x] Trang tài khoản hiển thị phiên thật; lịch sử hoạt động phân trang các nội
  dung/câu trả lời còn công khai; nội dung đã lưu hoạt động.
- [x] Thành viên cập nhật tên hiển thị và đổi mật khẩu qua Identity; phiên hiện
  tại được làm mới sau thay đổi thành công.
- [x] Thành viên có giới thiệu công khai dạng văn bản thuần tối đa 500 ký tự;
  hồ sơ công khai không trả email.
- [x] Avatar tùy chọn dùng upload xác thực PNG/JPEG/WebP tối đa 2 MB; header và
  hồ sơ công khai dùng ảnh thật, fallback về chữ cái khi chưa có ảnh.
- [x] Chạy lại tour bằng liên kết "Hướng dẫn sử dụng" ở cuối trang (trang Tùy chỉnh đã bỏ ngày 2026-11-15).
- [x] Thông báo “câu trả lời mới” và “câu trả lời được chấp nhận” có bản ghi
  backend chống trùng, danh sách riêng tư, đánh dấu đã đọc và số chưa đọc thật.
- [x] Intro.js 8.6.0 build được với React/Vite; tour có bước phù hợp khách/thành
  viên, ghi trạng thái theo người dùng và có thể chạy lại. Package là AGPL-3.0,
  cần rà soát lại license nếu dự án chuyển sang mục đích thương mại.
- [x] Header một hàng trên desktop: điều hướng cạnh logo, tìm kiếm, menu bút
  Viết bài/Đặt câu hỏi; trang `/` là Bài viết và không lặp mục Trang chủ.
- [x] Roboto dùng cho nội dung, Open Sans cho tiêu đề; CSS Intro.js được cô lập
  và đã kiểm tra trực quan desktop/mobile, nút Bỏ qua không còn bị co chữ.
- [x] Theo dõi thành viên chống tự theo dõi/trùng; hồ sơ có số người theo dõi,
  kỹ năng theo thẻ và danh hiệu suy ra từ nội dung/câu trả lời/Sao thật.
- [x] Hồ sơ liên kết tới danh sách người theo dõi/đang theo dõi phân trang; DTO
  thành viên không trả email hoặc dữ liệu riêng tư.
- [x] Trang cá nhân hai cột: cột phải có Thành tích (bình chọn tốt, tổng lượt đọc
  tính ở backend, điểm danh tiếng), theo dõi, danh hiệu, kỹ năng; các tab Bài viết /
  Câu hỏi / Câu trả lời có Mới nhất / Nổi bật và Xem thêm. Đã kiểm tra trên Docker
  (desktop, mobile 375px, sáng/tối, không cuộn ngang) ngày 2026-12-06.
- [x] Bảng xếp hạng bài viết (lọc chuyên mục) và tác giả theo độ hot trong ngày / tuần /
  tháng / mọi lúc; khối Nổi bật tuần này ở trang chủ. API đã chạy với SQL Server trên
  Docker cho cả bốn khoảng thời gian; tham số sai trả 400. Kiểm tra trình duyệt
  1024px, 1366px, mobile 375px, sáng/tối ngày 2026-12-06.
- [x] Gợi ý tác giả nên theo dõi ở cột phải trang chủ: chấm điểm theo kỹ năng, bài đã
  lưu / bình chọn và bài đã đọc 90 ngày; khách và thành viên mới nhận tác giả nổi bật;
  nút Theo dõi và Đổi. Đã chạy API trên Docker với một tài khoản QA (khách, thành viên
  mới, sau khi có sở thích, sau khi theo dõi) và kiểm tra trình duyệt 1366px, mobile
  375px tối ngày 2026-12-06; tài khoản QA đã xóa.
- [x] Trung tâm sáng tác `/creator`: năm số liệu 7 / 30 / 90 ngày so với kỳ trước, biểu
  đồ theo ngày và bảng số liệu từng bài. API đã chạy trên Docker ngày 2026-12-06 với
  hai tài khoản QA (tác giả và người đọc): đủ năm số liệu, không tính lượt tác giả tự
  lưu, điểm bài mới được ẩn trong bảng, tham số sai trả 400, khách trả 401. Kiểm tra
  trình duyệt 1366px sáng (đổi số liệu, đổi kỳ, sắp xếp, chú thích khi rê chuột, bảng
  số liệu từng ngày) và mobile 375px tối (thẻ 2 cột, bảng cuộn ngang trong khung, trang
  không cuộn ngang) cùng ngày; tài khoản QA đã xóa.
- [x] Mục lục trang đọc bài tô sáng phần đang đọc và tự cuộn danh sách mục lục để dòng
  đó luôn hiện. Kiểm tra trên Docker ngày 2026-12-07 với một bài QA 16 đề mục: đầu bài
  chưa tô, tới từng đề mục tô đúng dòng, giữa hai đề mục giữ dòng trước, bấm mục lục thì
  tô đúng đề mục vừa nhảy tới; 1366px sáng/tối (chữ đạt 5,55:1 và 6,04:1) và mobile
  375px tối; tài khoản QA đã xóa.
- [x] Frontend gọi API bằng axios: một instance có timeout 60 giây (tải tệp 5 phút),
  interceptor gắn token, làm mới phiên một lần khi gặp 401 và đổi mọi lỗi thành
  `ApiError` tiếng Việt. Kiểm thử giả adapter của axios thay cho fetch. Kiểm tra trên
  Docker ngày 2026-12-07 với một tài khoản QA: khôi phục phiên khi tải lại, trang cần
  đăng nhập tải được, sai mật khẩu báo đúng câu, đăng nhập được, tải tệp tới được API;
  tài khoản QA đã xóa.
- [x] Hai ngôn ngữ tiếng Việt / tiếng Anh cho mọi trang trừ khu quản trị: i18next +
  react-i18next, nút đổi ngôn ngữ trên header, từ điển theo module (bản tiếng Anh cùng kiểu
  với bản tiếng Việt nên thiếu khóa thì tsc báo lỗi), số và ngày định dạng theo ngôn ngữ,
  hai bản Chính sách bảo mật / Điều khoản. API đọc `Accept-Language` và dịch lỗi, thông
  báo, huy hiệu, lý do gợi ý tác giả, hoạt động và email xác minh / đặt lại mật khẩu theo
  bảng `EnglishCatalog` (khóa là câu tiếng Việt); test đọc mã nguồn bằng Roslyn báo câu
  còn thiếu bản dịch. Xóa tài khoản nhận cả `XÓA` và `DELETE`. Backend 891 test, frontend
  259 test. Kiểm tra trên Docker ngày 2026-12-07: đổi ngôn ngữ đổi cả `<html lang>` và
  tiêu đề tab; trang chủ, bài viết, hồ sơ, đăng ký, tài khoản, Chính sách bảo mật bằng
  tiếng Anh; lỗi validation, 401, 404 và "cần xác minh email" trả tiếng Anh; email xác
  minh (Mailpit) viết tiếng Anh; huy hiệu đổi theo ngôn ngữ dù có output cache; tài khoản
  QA tự xóa bằng chữ `DELETE` rồi được dọn khỏi cơ sở dữ liệu.
- [x] Trang kỹ năng hiển thị tổng nội dung công khai, số thành viên và danh sách
  người dùng thẻ theo đóng góp giảm dần.
- [ ] Kiểm thử tổng hợp Khách, Thành viên A/B và Quản trị viên trên SQL Server
  local sau các migration mới vẫn cần thực hiện.
  Lần chạy gần nhất trong môi trường Codex dừng ở `Failed to generate SSPI
  context`; cần chạy bằng tài khoản Windows của máy phát triển.

## Quyết định nghiệp vụ đã áp dụng

- Tác giả chỉ xóa mềm chủ đề chưa có câu trả lời công khai; nội dung đã có đóng
  góp cộng đồng dùng luồng kiểm duyệt riêng của quản trị viên.
- Hội thoại hiển thị tối đa hai cấp; trả lời cấp hai được gắn về câu trả lời gốc.
- Quản trị viên được dùng chức năng thành viên; backend vẫn kiểm tra quyền sở
  hữu và quyền quản trị theo từng endpoint.
- Avatar là ảnh tùy chọn; giao diện tiếp tục dùng chữ cái khi tài khoản chưa tải
  ảnh hoặc ảnh không còn khả dụng.

## Quyết định/cấu hình còn cần xác nhận

- Chu kỳ “câu hỏi nhiều câu trả lời” đang dùng giả định đơn giản 30 ngày và hiển
  thị rõ trên giao diện; có thể đổi qua query/config nếu nghiệp vụ chốt khác.
- License/key Froala và điều kiện license Intro.js.

Các mục này không chặn P1 và phần công khai độc lập của P2.

## Kiểm chứng P0

```text
dotnet build backend/TechForum.Api.csproj --no-restore
Build succeeded, 0 warnings, 0 errors.

npm run lint
eslint: passed.

npm run build
TypeScript + Vite build: passed.
```

Astryx 0.6.5 được xác minh từ registry chính thức: yêu cầu React/ReactDOM >=19,
`@stylexjs/stylex` ^0.19.0 và Node >=22.13; repo hiện đáp ứng React 19.2 và
Node 22.19. Tài liệu chính thức: <https://astryx.atmeta.com/components>.

## Kiểm chứng P1

```text
dotnet build backend/TechForum.Api.csproj --no-restore
Build succeeded, 0 warnings, 0 errors.

dotnet test backend.Tests/TechForum.Api.Tests.csproj --no-restore
Passed: 4, Failed: 0, Skipped: 0.

dotnet format backend/TechForum.Api.csproj --verify-no-changes --no-restore
Passed, không có file cần format.

npm run lint
eslint: passed.

npm run build
TypeScript + Vite build: passed, 2106 modules transformed.
```

Kiểm thử tích hợp trình duyệt với API và SQL Server thật:

- Khách tải được 3 chuyên mục; khi API dừng thấy lỗi kết nối và `Thử lại` tải lại thành công.
- Route `/tai-khoan` mở modal đăng nhập; đăng ký giữ `returnUrl=/tai-khoan`.
- Đăng nhập thành công về `/tai-khoan`, hiển thị đúng tên/email/role từ `/api/auth/me`.
- Đăng xuất xóa phiên và về trang chủ; lỗi thứ tự authentication/CSRF được phát hiện và sửa.
- Đăng ký trùng email hiển thị nội dung tiếng Việt từ `application/problem+json`.
- Trang đăng nhập được kiểm tra trực quan ở desktop và viewport mobile 390×844.

## Kiểm chứng P2 đang thực hiện

```text
dotnet build backend/TechForum.Api.csproj --no-restore
Build succeeded, 0 warnings, 0 errors.

dotnet test backend.Tests/TechForum.Api.Tests.csproj --no-restore
Passed: 8, Failed: 0, Skipped: 0.

npm run lint
eslint: passed.

npm run build
TypeScript + Vite build: passed, 2111 modules transformed.
```

API danh sách, lọc, chi tiết và lỗi query đã được gọi trực tiếp với SQL Server
trước khi nối frontend. `GET /api/profiles/techforum-development-author` trả 200,
2 nội dung công khai và không có email; mã thành viên không tồn tại trả 404.
Luồng frontend mới chưa kiểm thử thủ công trên trình duyệt theo yêu cầu tạm hoãn
kiểm thử của người dùng.

API tạo nội dung P3 đã được gọi với cookie thành viên, CSRF token và SQL Server
thật. Bản nháp mã `3` trả `201`, `bodyHtml` đã loại `onclick`/`script`, trạng thái
`draft`, và endpoint công khai trả `404` cho bản nháp. Bộ test backend sau bước
này: Passed 12, Failed 0, Skipped 0.

Frontend P3: `npm run lint` và `npm run build` đạt (2.120 module); `npm audit`
không phát hiện lỗ hổng. Chunk Froala lazy-load khoảng 1,98 MB (548 KB gzip) vẫn
có cảnh báo kích thước từ Vite và cần theo dõi, nhưng bundle chính còn khoảng
488 KB. Chưa chạy luồng soạn trên trình duyệt theo yêu cầu tạm hoãn kiểm thử.

Endpoint nội dung cá nhân đã kiểm tra với SQL Server: thành viên A nhận đúng bản
nháp mã `3`, còn khách nhận `401`. Backend đạt 13/13 test; frontend sau khi nối
trang quản lý đạt lint và build (2.130 module). Chưa kiểm thử thủ công trên trình
duyệt theo yêu cầu tạm hoãn.

Upload ảnh thật đã trả `201` với JSON `{ "link": "/media/images/{guid}.png" }`;
GET URL trả 200, `Content-Type: image/png`, `X-Content-Type-Options: nosniff`.
File và cookie kiểm thử đã được xóa ngay sau kiểm tra. Backend đạt 16/16 test.

Sau khi bổ sung ownership, migration `AddMediaOwnership` đã áp dụng trên SQL
Server local. Upload trả `201` với JSON
`{ "id": "c4aeb640-2412-42b0-b8f0-3d9b2ec43970", "link": "/media/images/c4aeb640241242b0b8f03d9b2ec43970.png" }`;
GET file trả 200 `image/png` và `nosniff`; `DELETE /api/media/{id}` trả 204 và
GET lại file trả 404. File/bản ghi media thử nghiệm đã được xóa. Backend đạt
19/19 test, build/format sạch và EF báo không còn model change chưa có migration.

Contract upload cuối cùng đã gọi lại với SQL Server thật:
`{ "id": "6c30f134-53a8-4e82-b201-7e665df3bc8f", "link": "http://localhost:5045/media/images/6c30f13453a84e82b2017e665df3bc8f.png", "path": "/media/images/6c30f13453a84e82b2017e665df3bc8f.png" }`;
DELETE trả 204 và tài khoản/file test đã được dọn. Frontend lint/build đạt với
2.170 module; bundle Froala lazy khoảng 1,98 MB (549 KB gzip), vẫn có cảnh báo
chunk lớn. Trình duyệt xác nhận khách vào `/viet-bai` thấy modal đăng nhập và
không có console error; luồng upload thành viên trên UI còn cần kiểm thử thủ công.

API quản lý nội dung đã kiểm tra với SQL Server thật: tạo bản nháp mã `5`,
`GET /api/topics/mine/5` trả đúng nội dung, `PUT /api/topics/5` đổi sang câu hỏi
đã xuất bản, `DELETE /api/topics/5` trả 204 và GET riêng sau xóa trả 404. Dữ liệu
tích hợp đã được dọn. Backend đạt 23/23 test. Frontend sửa/xóa đạt lint/build;
luồng thành viên trên trình duyệt vẫn chờ kiểm thử thủ công.
