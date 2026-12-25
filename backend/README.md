# TechForum API

## Bảng tin, gợi ý và đánh giá câu trả lời — 2026-10-21

- `GET /api/topics/following`: cùng bộ lọc/phân trang với `/api/topics`, nhưng
  chỉ lấy nội dung công khai của tác giả đang được tài khoản hiện tại theo dõi.
  Danh tính lấy từ JWT; khách nhận 401.
- `GET /api/topics?sort=weekly`: xếp hoạt động trong 7 ngày gần nhất, kể cả bài
  đăng từ trước. Điểm = bình chọn tốt × 2 + lượt lưu × 2 + trả lời cấp một công khai × 3.
  Không tính hoạt động của tác giả chủ đề, bản ghi tương lai hoặc phản hồi ẩn/xóa;
  chỉ trả chủ đề có điểm. Thứ tự: điểm, ngày đăng, ID giảm dần; bài ghim không
  thay đổi thứ hạng tuần. Bộ lọc chuyên mục/thẻ/loại/trạng thái vẫn áp dụng.
  Đây là quy tắc xếp hạng cố định, không phải mô hình AI.
- `GET /api/topics/{topicId}/related`: tối đa 4 preview công khai, loại chính
  chủ đề nguồn; ưu tiên số thẻ chung, cùng chuyên mục, ngày đăng rồi ID giảm dần.
  Chỉ chọn ứng viên chung thẻ hoặc chuyên mục. Nguồn không công khai trả 404.
- `GET /api/topics/{topicId}/answers?sort=oldest|helpful`: mặc định `oldest`;
  `helpful` xếp số bình chọn giảm dần, rồi thời điểm tạo/ID tăng dần.
  `aroundAnswerId` tìm đúng trang trong cả hai thứ tự. DTO thêm `helpfulCount`
  và `isHelpful` của người đang xem; khách luôn nhận `isHelpful=false`.
- `PUT`/`DELETE /api/topics/{topicId}/answers/{answerId}/helpful`: trả
  `{ helpfulCount, isHelpful }`, yêu cầu access token. Khóa chính kép
  `(AnswerId, UserId)` chống bình chọn trùng, kể cả hai request đồng thời.
  PUT tự bình chọn trả 409; tài nguyên không công khai/sai chủ đề trả 404.
  Thêm/bỏ lặp lại idempotent và không thay đổi đáp án được chấp nhận.

Migration `20261021022005_AddAnswerHelpfulVotes` chỉ thêm bảng và chỉ mục;
đã áp dụng trên SQL Server local. Phản hồi con chỉ công khai khi cha còn tồn tại,
cùng chủ đề, là trả lời gốc và chưa bị ẩn/xóa. Quy tắc này được áp dụng đồng bộ
cho danh sách, số đếm, hoạt động, hồ sơ, dashboard và liên kết báo cáo cá nhân.

## Quản trị và báo cáo — cập nhật 2026-10-21

- `GET /api/admin/dashboard?startDate=2026-10-01&endDate=2026-10-21`:
  khoảng ngày bao gồm hai đầu, theo giờ Việt Nam, mặc định 30 ngày và tối đa
  366 ngày. `totals` là tổng hiện tại; `period`, `activitySeries`, `categories`
  và `questions` áp dụng khoảng ngày. Chuỗi ngày có cả những ngày bằng 0.
  Bài/câu hỏi tính theo ngày xuất bản; câu trả lời và thành viên theo ngày tạo.
  Chỉ số nội dung chỉ tính bản ghi còn công khai, không tính nháp, ẩn hoặc xóa.
  Báo cáo chờ và nhật ký gần đây thể hiện công việc hiện tại, không giới hạn theo kỳ.
- `GET /api/admin/audit-logs`: phân trang cùng `keyword`, `administratorId`,
  `action`, `from`, `to`; ngày lọc theo giờ Việt Nam.
- `GET /api/admin/topics/{id}`: xem trước HTML được làm sạch, chỉ quản trị viên.
  Danh sách nội dung thêm `visibility=draft`; `visible` chỉ gồm nội dung công khai.
- `PUT /api/admin/accounts/{id}/lock`: `{ isLocked, reason, lockoutEndUtc }`.
  Khóa phải có lý do; thời hạn phải ở tương lai hoặc `null` để khóa vô thời hạn.
  Danh sách hỗ trợ `status=locked|unlocked`, `role=administrator|member`.
  Không cho tự khóa hoặc khóa tài khoản quản trị. Thay đổi và nhật ký cùng transaction.
- `GET /api/reports/mine`: chỉ báo cáo của tài khoản hiện tại, phân trang và lọc
  `status=pending|accepted|rejected`. Không trả tiêu đề/liên kết nội dung đã mất
  tính công khai. Xử lý báo cáo lưu kết quả, thông báo và nhật ký cùng transaction;
  xử lý lặp trả 409. Chấp nhận báo cáo ghi nhận kết quả xem xét; thao tác ẩn/khóa
  chủ đề được thực hiện riêng trong quản lý nội dung.
- Tác giả nhận thông báo kèm lý do khi nội dung bị ẩn/khôi phục hoặc khóa/mở
  thảo luận. Thông báo có thể đọc ngay cả khi nội dung không còn công khai.
- `GET /api/topics?questionStatus=unanswered|unsolved|solved`: ba nhóm câu hỏi
  lần lượt là chưa có trả lời cấp một công khai, có trả lời nhưng chưa có đáp án
  hợp lệ được chấp nhận, và có đáp án cấp một công khai được chấp nhận.
  Không kết hợp bộ lọc này với loại Bài viết.

## Khôi phục mật khẩu qua email

`POST /api/auth/forgot-password` nhận `{ email }`, trả 202 với thông báo giống
nhau cho tài khoản tồn tại hoặc không tồn tại. Khi chưa cấu hình email/URL tin
cậy, API trả 503 cho mọi email. Lỗi SMTP được ghi bằng thông báo chung, không
ghi địa chỉ hay token vào log. Không bật ghi nội dung request cho hai endpoint này.

`POST /api/auth/reset-password` nhận `{ email, token, newPassword }`, trả 204
khi thành công hoặc 400 khi token/mật khẩu không hợp lệ. Liên kết có hiệu lực
30 phút, token nằm trong fragment URL và không dùng lại được. Sau reset, access
token cũ mất hiệu lực ở request tiếp theo và mọi refresh token bị thu hồi; khóa
kiểm duyệt vẫn được giữ nguyên, còn khóa tạm vì nhập sai mật khẩu được mở luôn (chủ email
đã chứng minh quyền) và số lần nhập sai đếm lại từ 0.
Giới hạn theo IP: 5 yêu cầu gửi email và 20 lần đặt lại mật khẩu mỗi 15 phút,
hai ngân sách độc lập.

Cấu hình bằng biến môi trường của tiến trình backend, không commit thông tin SMTP:

```powershell
$env:RecoveryEmail__Host = 'smtp.example.com'
$env:RecoveryEmail__Port = '587'
$env:RecoveryEmail__UseTls = 'true'
$env:RecoveryEmail__Username = '<tai-khoan-SMTP>'
$env:RecoveryEmail__Password = '<mat-khau-SMTP>'
$env:RecoveryEmail__FromAddress = 'no-reply@example.com'
$env:RecoveryEmail__ReplyToAddress = 'contact@example.com'
$env:RecoveryEmail__FrontendUrl = 'http://localhost:5173'
```

`FrontendUrl` phải là HTTPS, trừ `http://localhost` khi chạy trên máy. Cổng 465 dùng TLS ngay khi kết nối, các cổng
khác (587, 2525) dùng STARTTLS; MailKit xác minh chứng thư mặc định. SMTP không TLS chỉ được phép với máy chủ mail trên
chính máy (`localhost`) hoặc Mailpit trong Docker (`mailpit`). Cùng một cấu hình `RecoveryEmail` dùng cho email quên mật
khẩu và email xác minh tài khoản. `ReplyToAddress` (tùy chọn) là hộp thư nhận thư khi người dùng bấm "Trả lời".

**Mailpit khi chạy Docker:** nếu `.env` để trống `SMTP_HOST`, API gửi email vào Mailpit (một máy nhận thư giả, không gửi
ra ngoài). Mở http://localhost:8025 để đọc email và bấm link trong đó.

## Xác minh email

- Đăng ký xong, tài khoản chưa xác minh và API gửi email có link `{FrontendUrl}/verify-email#userId=...&token=...`,
  dùng được trong 24 giờ. Token nằm sau dấu `#` nên không đi lên máy chủ web hay vào header Referer.
- Chưa xác minh vẫn đăng nhập và đọc được, nhưng đăng/sửa bài, trả lời, bình chọn, đánh dấu hữu ích, báo cáo và tải
  ảnh/video trả 403 "Bạn cần xác minh email" (filter `[RequireVerifiedEmail]`). Trang hiện thanh nhắc có nút "Gửi lại email".
- Được tính là đã xác minh khi: bấm link trong email, đặt lại mật khẩu thành công (cũng chứng minh giữ hộp thư), hoặc
  đăng nhập Google với cùng email.
- Tài khoản chưa xác minh và chưa có hoạt động nào bị tự xóa sau `EmailVerification:UnverifiedAccountDays` ngày (mặc
  định 7), chạy khi API khởi động và mỗi ngày một lần. Tài khoản có từ trước tính năng này được migration
  `MarkExistingEmailsConfirmed` coi là đã xác minh.

| Endpoint | Ghi chú |
| --- | --- |
| `POST /api/auth/email-verification` | Cần đăng nhập; gửi lại email. 409 nếu đã xác minh, 503 nếu chưa cấu hình email, 429 sau 5 lần/15 phút |
| `POST /api/auth/email-verification/confirm` | `{ userId, token }`, không cần đăng nhập; 204 khi xong, 400 khi link sai hoặc hết hạn |

## Đăng nhập bằng Google

Không dùng Firebase. Nút "Đăng nhập bằng Google" (Google Identity Services) trả cho trình duyệt một ID token; trang
gửi nó tới `POST /api/auth/google` `{ "credential": "..." }`. API kiểm tra token bằng `Google.Apis.Auth` (chữ ký, hạn dùng,
và token phải cấp cho đúng Client ID của TechForum), rồi trả phiên như đăng nhập thường (access token và refresh cookie).

- Tài khoản Google đã liên kết thì đăng nhập; email đã có tài khoản thì liên kết vào tài khoản đó; email mới thì tạo thành
  viên không mật khẩu. Liên kết lưu ở bảng `AspNetUserLogins` có sẵn của Identity.
- Tài khoản đã xác minh email thì giữ nguyên mật khẩu, Google chỉ thêm một cách đăng nhập.
- Tài khoản đăng ký bằng mật khẩu nhưng chưa xác minh email có thể do người khác lập trước bằng email này, nên khi chủ email
  đăng nhập Google thì mật khẩu cũ bị bỏ và mọi phiên cũ bị đăng xuất; muốn có mật khẩu lại thì dùng "Quên mật khẩu".
- 401 khi Google không chấp nhận token hoặc email Google chưa xác minh; 423 khi tài khoản bị khóa; 503 khi chưa cấu hình.

Cấu hình (Client ID không phải bí mật, nó nằm trong JavaScript của trang):

1. Google Cloud Console → APIs & Services → OAuth consent screen: tạo màn hình đồng ý (External).
2. Credentials → Create credentials → OAuth client ID → Web application. Ở "Authorized JavaScript origins" thêm
   `http://localhost:5173`, `http://localhost` (nút Google trên localhost cần cả địa chỉ không có cổng), `http://localhost:8088`
   và sau này địa chỉ Vercel.
3. API: `dotnet user-secrets set "GoogleAuth:ClientId" "<client id>"`; frontend: `VITE_GOOGLE_CLIENT_ID=<client id>` trong
   `frontend/.env`; Docker: `GOOGLE_CLIENT_ID=<client id>` trong `.env`.

## Chạy môi trường phát triển

API dùng .NET 9, EF Core và SQL Server. Cấu hình mặc định trong
`appsettings.Development.json` dùng SQL Server mặc định trên máy với Windows
authentication và tạo cơ sở dữ liệu `TechForumDev`.

Có thể thay connection string mà không sửa file được commit:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=DESKTOP-5J0CNUJ;Database=TechForumDev;Trusted_Connection=True;Encrypt=False"
dotnet run --launch-profile http
```

Không commit mật khẩu. Khi dùng SQL authentication, đặt connection string bằng
biến môi trường, .NET user secrets hoặc `appsettings.Local.json` (đã được ignore).
`Encrypt=False` chỉ dành cho SQL Server local phục vụ phát triển; môi trường triển
khai phải bật mã hóa và dùng chứng thư hợp lệ.

Ở môi trường Development, ứng dụng tự áp dụng migration còn thiếu và seed riêng
từng nhóm dữ liệu khi bảng `Categories` hoặc `Tags` tương ứng đang rỗng. Các môi
trường khác không tự migrate và không seed.

## Cấu trúc thư mục

Vẫn ba tầng Controller → Service → Repository → DbContext, nhưng **bên trong mỗi tầng** file được chia theo cùng một bộ nhóm chức năng:
`Auth`, `Topics`, `Answers`, `Interactions` (bình chọn, lưu bài, danh tiếng), `Members` (hồ sơ, theo dõi, kỹ năng, hoạt động, avatar),
`Catalog` (chuyên mục, thẻ), `Media`, `Moderation` (lọc từ cấm, kiểm tra nội dung, báo cáo vi phạm), `Notifications`, `Punishments` (cấm đăng bài), `Banners`, `Admin`,
`Statistics`. Ví dụ bình chọn nằm ở `Controllers/Interactions/`, `Services/Interactions/`, `Data/Repositories/Interactions/`, `DTOs/Interactions/`.

- Interface nằm cạnh lớp cài đặt (`Services/Interactions/IVoteService.cs` cạnh `VoteService.cs`); không còn thư mục `Interfaces` riêng.
- Thư mục chỉ để sắp xếp: namespace vẫn theo tầng (`TechForum.Api.Services`, `TechForum.Api.Data.Repositories`, `TechForum.Api.Dtos`,
  `TechForum.Api.Controllers`), nên chuyển file giữa các nhóm không phải sửa `using`.
- `Models/`, `Configuration/`, `Filters/`, `Middleware/`, `Enums/`, `Data/Migrations/` giữ nguyên; `DTOs/PagedResultDto.cs` dùng chung nên ở gốc.
- `Localization/`: đọc `Accept-Language` và bảng dịch tiếng Anh (xem mục Trả lời theo ngôn ngữ).
- `backend.Tests/Services/<Nhóm>/` và `backend.Tests/Data/<Nhóm>/` chia theo cùng các nhóm.

## Trả lời theo ngôn ngữ (Accept-Language)

Trang web có tiếng Việt và tiếng Anh. API đọc header `Accept-Language` (`Localization/RequestLanguage.cs`): ngôn ngữ được hỗ
trợ có trọng số `q` cao nhất là tiếng Anh thì trả tiếng Anh, còn lại tiếng Việt. Khu quản trị luôn gửi `vi`.

- Service vẫn viết câu tiếng Việt như cũ. Bảng `Localization/EnglishCatalog.cs` lấy **chính câu tiếng Việt làm khóa** (như
  gettext) và cho bản tiếng Anh. Câu có phần thay đổi ghi `{0}`, `{1}`... theo thứ tự; bản tiếng Anh dùng `{0}` (chép nguyên,
  vd tên bài), `{0:t}` (dịch tiếp, vd "5 phút"), `{0:tl}` (dịch rồi viết thường chữ đầu) và `{0|one|other}` (số ít, số nhiều).
  Câu không có trong bảng giữ nguyên tiếng Việt.
- Dịch ở chỗ trả về: `Filters/ProblemMessageFilter.cs` dịch mọi ProblemDetails từ controller (tiêu đề, mô tả, lỗi từng trường);
  lỗi 500, 401/403 của JWT, phiên bị thu hồi và giới hạn tần suất cũng đi qua `ProblemLanguage.Localize`.
- Dữ liệu có chữ do server viết được dịch khi đọc ra qua `ITextLocalizer`: thông báo (lưu bằng tiếng Việt), huy hiệu hồ sơ,
  lý do gợi ý tác giả, mô tả hoạt động. Email xác minh và đặt lại mật khẩu viết theo ngôn ngữ của trang lúc gửi.
- Xóa tài khoản nhận chữ xác nhận `XÓA` hoặc `DELETE`.
- Output cache lưu riêng từng ngôn ngữ (`VaryByValue`), và mọi câu trả lời có `Vary: Accept-Language` cho proxy/CDN.
- Không dịch: câu của khu quản trị, log, exception, dữ liệu người dùng nhập (tên bài, lý do quản trị viên tự viết).
- `backend.Tests/Localization/EnglishCatalogTests.cs` đọc mã nguồn bằng Roslyn: câu tiếng Việt thành viên thấy mà chưa có bản
  dịch, hoặc câu trong bảng đã không còn trong code, đều làm test đỏ. Thêm câu mới thì thêm một dòng vào `EnglishCatalog`.

## Mã định danh (GUID)

Mọi bảng có khóa chính riêng (`Topics`, `Answers`, `Categories`, `Tags`, `Banners`, `BannedWords`, `ContentReports`,
`Notifications`, `AdminAuditLogs`, `RefreshTokens`, cùng với `Drafts` và `MediaAssets` vốn đã dùng từ trước) đều dùng
`uniqueidentifier` (GUID) thay cho số nguyên tăng dần, nên địa chỉ như `/topics/5` không thể đoán bằng cách đếm. Tài khoản
vẫn dùng chuỗi GUID của ASP.NET Identity. Các cột đếm và điểm (`Score`, `ViewCount`, `ShareCount`, `Reputation`…) vẫn là `int`.

- Trong route, id là `{id:guid}`, `{topicId:guid}`, `{answerId:guid}`…; một số nguyên hoặc chuỗi khác trả `404` (route không khớp),
  còn tham số query như `categoryId`, `tagId`, `aroundAnswerId` sai định dạng hoặc là GUID rỗng trả `400`.
- JSON trả id là chuỗi chữ thường, ví dụ `"0f8fad5b-d9cb-469f-a165-70867728950e"`; thông báo lưu liên kết và khóa nguồn dưới dạng
  `/topics/{guid}#answer-{guid}`, `new-answer:{guid}:{guid}`.
- EF Core tự sinh GUID tuần tự khi thêm dòng (không đặt `Id` bằng tay), để chỉ mục cụm không bị phân mảnh.
- Migration `ConvertIdsToGuid` đổi dữ liệu đang có: thêm cột GUID mới cho từng dòng, ánh xạ lại mọi khóa ngoại (kể cả phiếu bầu theo
  `TargetType`), viết lại id nằm trong chữ (đích của nhật ký quản trị, liên kết và khóa của thông báo, danh sách thẻ trong bản nháp), rồi
  dựng lại khóa chính, chỉ mục, khóa ngoại và ràng buộc kiểm tra theo đúng tên cũ. Số thứ tự cũ không được giữ nên **không có
  `Down`**: hãy sao lưu cơ sở dữ liệu trước khi áp dụng.
- Các ca kiểm thử dùng `TestIds.Id(n)` để đặt tên id GUID bằng một số nhỏ cho dễ đọc.

## Endpoint M1

- `GET /api/categories`: danh sách chuyên mục, sắp theo `displayOrder`, `name`, `id`.

Luồng xử lý cho chức năng chuyên mục là
`CategoriesController` → `CategoryService` → `CategoryRepository` → EF Core.

## Thẻ công khai P2

- `GET /api/tags`: danh sách thẻ đang hoạt động, sắp theo `name`, `id`.

Entity `Tag` có `IsActive` để hỗ trợ ngừng sử dụng ở phần quản trị sau này, nhưng
DTO công khai không lộ cờ nội bộ này. Luồng xử lý là
`TagsController` → `TagService` → `TagRepository` → EF Core.

## Nội dung công khai P2

- `GET /api/topics`: danh sách phân trang; hỗ trợ `page`, `pageSize` (tối đa 50),
  `keyword`, `type` (`Article`/`Question`), `categoryId`, `tagId` và `authorId`
  (chỉ bài công khai của một thành viên, dùng cho các tab trên trang cá nhân).
- `GET /api/topics/{id}`: chi tiết nội dung công khai hoặc Problem Details 404.

Endpoint công khai chỉ đọc nội dung `Published`, có thời điểm xuất bản, chưa xóa
mềm và chưa bị kiểm duyệt ẩn. Thứ tự ổn định: ghim trước, sau đó thời điểm xuất
bản và `id` giảm dần. DTO tác giả chỉ có `id` và `displayName`, không trả email.

`Draft`/`Published` là trạng thái vòng đời; `IsDeleted`,
`IsHiddenByModerator`, `IsDiscussionLocked` và `IsPinned` là các trạng thái độc
lập. HTML seed là nội dung development tin cậy; endpoint ghi ở P3 chỉ được mở sau
khi có bước làm sạch HTML phía server.

## Upload media (Cloudinary)

Ảnh và video được lưu trên **Cloudinary**; cơ sở dữ liệu chỉ giữ địa chỉ https mà
Cloudinary trả về (cột `PublicUrl` của `MediaAssets`) và id của tệp trên Cloudinary
(cột `RelativePath`). Avatar và ảnh banner cũng lưu cùng nơi (thư mục `avatars`,
`banners`). Backend nhận tệp, tự kiểm tra rồi mới đẩy lên Cloudinary; khóa API không
bao giờ gửi cho trình duyệt.

### Cấu hình (bắt buộc để tải tệp lên)

Lấy `Cloud name`, `API Key`, `API Secret` ở trang Dashboard của Cloudinary rồi đặt bằng
user secrets (không commit vào file):

```powershell
cd backend
dotnet user-secrets set "Cloudinary:CloudName" "<cloud name>"
dotnet user-secrets set "Cloudinary:ApiKey" "<api key>"
dotnet user-secrets set "Cloudinary:ApiSecret" "<api secret>"
```

Hoặc biến môi trường `Cloudinary__CloudName`, `Cloudinary__ApiKey`, `Cloudinary__ApiSecret`.
`Cloudinary:Folder` (mặc định `techforum`) là thư mục chứa mọi tệp của site; đặt tên khác
cho môi trường khác (ví dụ `techforum-dev`). Khi chưa cấu hình, API vẫn chạy và hiển thị
nội dung cũ, nhưng các endpoint tải tệp lên trả **503** kèm lời giải thích.

### Kiểm duyệt ảnh bằng AI (tuỳ chọn)

Đặt `Cloudinary:ImageModeration` = `aws_rek` để Cloudinary kiểm tra mọi ảnh (ảnh bài viết, avatar,
banner) bằng add-on **Amazon Rekognition AI Moderation** ngay lúc tải lên. Trước đó phải đăng ký
add-on trong Cloudinary Console → Add-ons (gói miễn phí có hạn mức nhỏ mỗi tháng).

- Ảnh bị từ chối (khỏa thân, bạo lực, ma túy...) bị xóa ngay trên Cloudinary (Cloudinary vẫn giữ
  bản dự phòng nếu không xóa) và API trả **400** "Ảnh có nội dung không phù hợp...".
- Khi add-on không kiểm tra được (chưa đăng ký, hết hạn mức tháng), ảnh vẫn được tải lên không
  kiểm duyệt và log ghi cảnh báo, để thành viên vẫn đăng bài được.
- Ảnh phải từ 80×80 pixel mới được kiểm tra. Video không được kiểm duyệt bằng AI (kết quả của
  Cloudinary trả về sau qua webhook); video vi phạm được xử lý bằng báo cáo của thành viên.
- Để trống (mặc định): không kiểm duyệt.
- Mỗi nhóm có ngưỡng riêng, số càng nhỏ chặn càng chặt (mặc định 0.5). Cấu hình đang dùng:
  `aws_rek:explicit_nudity:0.3:hate_symbols:0.3:visually_disturbing:0.4:weapons:0.85:revealing_clothes:0.8:alcohol:ignore:tobacco:ignore:gambling:ignore`
  (khoả thân, biểu tượng thù ghét, ảnh ghê rợn chặt hơn; ảnh chỉ có vũ khí như ảnh game, hở hang nhẹ nới ra; rượu bia,
  thuốc lá, cờ bạc bỏ qua). Ảnh bị từ chối được ghi vào log kèm nhãn và điểm của AI, ví dụ
  "Weapon Violence (Violence) 91%", để biết vì sao bị chặn mà chỉnh ngưỡng.
- AI không đọc chữ trong ảnh và không có nhóm cho biểu tình hay nội dung chính trị; phần đó dựa vào báo cáo của
  thành viên, tự ẩn khi đủ báo cáo và quản trị viên.

### Dọn tệp không còn dùng

`MediaCleanupBackgroundService` chạy mỗi `Media:CleanupIntervalMinutes` phút (mặc định 1.440, tức mỗi ngày một lần, để Azure SQL gói miễn phí được ngủ) và xóa trên Cloudinary
(`DestroyAsync`) các tệp không thuộc bài nào quá `Media:OrphanRetentionHours` giờ: ảnh tải lên rồi
bỏ, ảnh bị gỡ khỏi bài khi sửa, và ảnh của bài mà tác giả đã xóa. Bài bị quản trị viên ẩn giữ
nguyên tệp vì còn khôi phục được.

### Endpoint

- `POST /api/media/images`: multipart field `file`, hỗ trợ PNG/JPEG/GIF/WebP, tối đa 5 MB. Query `usage=answer`
  khi ảnh dùng cho câu trả lời: máy quét không trả lời được thì ảnh bị từ chối (503, "thử lại sau") thay vì chờ
  duyệt, vì câu trả lời hiện ngay cho mọi người. Mặc định `usage=topic`; giá trị khác trả 400.
- `POST /api/media/videos`: multipart field `file`, hỗ trợ MP4/WebM, tối đa 20 MB và 2 phút
  (`Media:MaxVideoBytes`, `Media:MaxVideoSeconds`). Thời lượng do Cloudinary đọc sau khi tải lên; video dài hơn bị
  xóa ngay và trả 400.

Hai endpoint yêu cầu access token. Backend kiểm tra kích thước, MIME và magic bytes,
bỏ tên tệp của client và đặt id ngẫu nhiên `{folder}/images|videos/{guid}`. Mỗi upload
có bản ghi chủ sở hữu trong `MediaAssets`. Contract trả về:
`{ "id": "guid", "link": "https://res.cloudinary.com/{cloud}/image/upload/v123/techforum/images/{guid}.png", "path": "<cùng địa chỉ>" }`.
Với tệp cũ lưu trên đĩa (`/media/...`) `link` là địa chỉ tuyệt đối của API còn `path` là
đường dẫn nội bộ. Địa chỉ phải được gửi nguyên trong `bodyHtml` khi tạo nội dung.

- Ảnh trong câu trả lời: API tìm địa chỉ ảnh trong `bodyHtml` (không cần gửi id). Mỗi ảnh phải là ảnh của chính người
  viết, đã quét xong (`Approved`), chưa thuộc bài hay câu trả lời khác; khi sửa thì được giữ ảnh của chính câu trả lời
  đó. Tối đa 20 ảnh một câu trả lời, tài khoản mới tối đa 5 (như bài viết); không có video. Ảnh được gắn qua cột
  `MediaAssets.AnswerId`; ảnh bị xóa khỏi câu trả lời khi sửa thì tách ra và được dọn như tệp mồ côi. Câu trả lời chỉ
  có ảnh, không có chữ, vẫn hợp lệ.
- Mã lỗi khi tải lên: **400** khi tệp không hợp lệ, gồm cả khi Cloudinary nhận được kết nối nhưng từ chối tệp
  (ví dụ vượt giới hạn dung lượng của gói: "Tệp vượt quá kích thước mà Cloudinary cho phép"; tệp không phải
  ảnh/video: "Cloudinary không đọc được tệp này"); **503** khi chưa cấu hình hoặc Cloudinary không phản hồi
  (người dùng thử lại sau). Giới hạn của ứng dụng (ảnh 5 MB, avatar 2 MB, video 20 MB) nhỏ hơn giới hạn của
  gói Free (ảnh 10 MB, video 100 MB), nên thường ứng dụng chặn trước; khi nâng giới hạn ứng dụng phải so với gói.

### Quy tắc địa chỉ

`MediaUrlRules` là nơi duy nhất quyết định địa chỉ nào thuộc site: đúng cloud name, đúng
thư mục, đúng loại (`image`/`video`), `https`, không query, không biến đổi. Bộ làm sạch HTML
chỉ giữ ảnh/video có địa chỉ như vậy (và địa chỉ `/media/images|videos/` của tệp cũ), nên
không thể chèn ảnh từ tài khoản Cloudinary khác vào bài viết. Việc xóa tệp cũng chỉ đụng
tới tệp nằm trong thư mục của site.

### Tệp cũ trên đĩa

Tệp lưu trước khi chuyển sang Cloudinary vẫn nằm ở `App_Data/uploads` và được phục vụ ở
`/media` để bài cũ không mất ảnh; chúng chỉ bị xóa khỏi đĩa khi gỡ/thay thế. Tệp mới không
ghi lên đĩa nữa.

Media chưa gắn vào chủ đề được dọn sau 24 giờ theo mặc định (xóa cả trên Cloudinary; tệp lỗi
được thử lại ở lần sau); cấu hình bằng `Media__OrphanRetentionHours`,
`Media__CleanupIntervalMinutes` và `Media__CleanupBatchSize`. Tệp đang được một bản nháp tự
lưu sử dụng không bị dọn.

Khi tạo chủ đề, client gửi thêm `mediaIds` chứa ID media thực sự xuất hiện trong
`bodyHtml`. Backend chỉ nhận media chưa dùng của chính tác giả, đối chiếu URL sau
khi làm sạch HTML và gắn chúng với chủ đề trong cùng lần `SaveChanges`. Media đã
gắn không còn được xóa bằng endpoint media riêng.

### Quản lý nội dung của thành viên

- `GET /api/topics/mine`: danh sách nội dung của chính tài khoản, lọc theo `keyword`, `type` và `status`
  (`draft`, `published`, `pending`; giá trị khác trả 400). Không có `status` là lấy tất cả.
- `GET /api/topics/mine/{id}`: lấy nội dung chưa xóa của chính tài khoản để sửa.
- `PUT /api/topics/{id}`: cập nhật metadata, HTML, thẻ, media và trạng thái
  nháp/xuất bản; slug giữ ổn định.
- `DELETE /api/topics/{id}`: xóa mềm nội dung của chính tài khoản.

Tài nguyên không tồn tại hoặc không thuộc tài khoản đều trả 404 để không lộ dữ
liệu của người khác. Xóa chủ đề là xóa mềm. Để giữ đóng góp cộng đồng, tác giả
chỉ được xóa chủ đề khi chưa có câu trả lời công khai; quản trị viên vẫn dùng
luồng kiểm duyệt ẩn/khôi phục riêng và không thay đổi cờ xóa của tác giả.

## Câu trả lời P4

- `GET /api/topics/{topicId}/answers?page=1&pageSize=20`: danh sách câu trả lời
  công khai, phân trang tối đa 50 phần tử; mặc định sắp theo thời điểm tạo rồi
  `id` tăng dần. Có thể chọn `sort=helpful` như contract ở đầu tài liệu.
- `POST /api/topics/{topicId}/answers`: thành viên đã đăng nhập gửi câu trả lời
  cấp một bằng `{ "bodyHtml": "<p>Nội dung trả lời</p>" }`, hoặc phản hồi bằng
  `{ "bodyHtml": "<p>Nội dung phản hồi</p>", "parentAnswerId": 12 }`, trả HTTP
  201. Nếu trả lời một phản hồi, backend chuẩn hóa về câu trả lời gốc để giới
  hạn giao diện ở hai cấp.
- `PUT /api/topics/{topicId}/answers/{answerId}/accepted`: tác giả của chủ đề
  loại Câu hỏi chọn hoặc thay đổi câu trả lời được chấp nhận, trả HTTP 200.

Backend làm sạch HTML trước khi lưu. Chủ đề không công khai trả 404; chủ đề đã
khóa thảo luận trả 409; dữ liệu rỗng hoặc quá 20.000 ký tự trả Validation Problem
HTTP 400. Thành viên có thể sửa/xóa phản hồi của mình; xóa câu trả lời đang được
chấp nhận đồng thời bỏ liên kết accepted answer. Trường `isAccepted` trong DTO câu trả
lời cho biết lựa chọn hiện tại; chỉ câu hỏi công khai và câu trả lời cấp một
thuộc đúng chủ đề mới được chấp nhận. DTO trả `parentAnswerId` và `replyingTo`
để frontend trình bày quan hệ hội thoại mà không trả entity EF trực tiếp.

## Lưu bài P5

- `GET /api/topics/{topicId}/bookmark`: số lượt lưu công khai và trạng thái của
  tài khoản hiện tại.
- `PUT`/`DELETE /api/topics/{topicId}/bookmark`: thêm hoặc bỏ lưu, yêu cầu đăng nhập.
- `GET /api/bookmarks?page=1&pageSize=10`: danh sách nội dung đã lưu của tài
  khoản, mới lưu trước và chỉ gồm chủ đề còn công khai.

Bookmark dùng khóa chính kép `(TopicId, UserId)`; thêm/bỏ được xử lý idempotent. Giao diện vẽ nút
lưu bằng hình ngôi sao, nhưng đây chỉ là lưu bài, không đổi điểm hay danh tiếng.

## Báo cáo nội dung P6

- `POST /api/reports`: báo cáo một `topic` hoặc `answer` với `targetId`, `reason`
  và mô tả tùy chọn tối đa 1.000 ký tự.
- Lý do hợp lệ: `spam`, `harassment`, `misinformation`, `copyright`, `other`;
  lý do `other` bắt buộc có mô tả.

Mỗi tài khoản chỉ có một báo cáo `Pending` trên cùng nội dung. Constraint lọc ở
SQL Server và xử lý unique conflict bảo vệ cả trường hợp request đồng thời. Bản
ghi đã có sẵn trạng thái, người/thời gian xử lý và ghi chú để dùng cho quản trị.

## Xác thực P1

Xác thực dùng ASP.NET Core Identity để quản lý tài khoản và JWT để đăng nhập.

- Access token (JWT, HS256) sống 15 phút, trả trong JSON và gửi bằng header
  `Authorization: Bearer <token>`. Token có `sub`, `role` và `stamp` (security
  stamp của tài khoản).
- Refresh token là chuỗi ngẫu nhiên nằm trong cookie `TechForum.Refresh`
  (HttpOnly, SameSite=Strict, path `/api/auth`, Secure khi chạy HTTPS). Database
  chỉ lưu giá trị băm SHA-256 trong bảng `RefreshTokens`. Chọn "Duy trì đăng
  nhập" (hoặc đăng nhập Google): cookie lưu lại 30 ngày, tính lại từ lần làm mới
  gần nhất, nên ai quay lại trong 30 ngày thì vẫn đăng nhập. Không chọn (hoặc vừa
  đăng ký): cookie phiên, đóng trình duyệt là đăng xuất, và token vẫn hết hạn sau
  1 ngày (cột `IsPersistent` giữ lựa chọn này qua các lần làm mới).
- Mỗi lần làm mới, refresh token được thay mới. Dùng lại token cũ sẽ thu hồi mọi
  token của tài khoản đó. Đổi mật khẩu, đặt lại mật khẩu và khóa tài khoản cũng
  thu hồi mọi refresh token.
- Middleware kiểm tra khóa tài khoản và security stamp trên mỗi request, nên
  access token của tài khoản bị quản trị viên khóa hoặc vừa đổi mật khẩu bị từ chối ngay.
- Nhập sai mật khẩu 5 lần liên tiếp thì tài khoản bị khóa tạm 15 phút (`Services/Auth/AccountLockoutRules.cs`, dùng
  chung cho cấu hình Identity và lời nhắn). Lời nhắn 401 luôn nhắc quy tắc này, giống nhau dù email có tồn tại hay không.
  Khi đang khóa tạm, 423 nói rõ còn bao nhiêu phút và gợi ý "Quên mật khẩu?"; khóa của quản trị viên (có `LockReason`)
  mới nhắn liên hệ quản trị viên. Khóa tạm chỉ chặn đăng nhập mới: phiên đang dùng vẫn chạy và vẫn làm mới được, để
  người lạ gõ sai email của bạn không đăng xuất được bạn. Khóa của quản trị viên thì chặn và thu hồi mọi phiên.
- Cấu hình: `Jwt__SigningKey` (bắt buộc, ít nhất 32 ký tự; backend không chạy
  nếu thiếu), `Jwt__Issuer`, `Jwt__Audience`, `Jwt__AccessTokenMinutes`,
  `Jwt__RefreshTokenDays`, `Jwt__ShortRefreshTokenDays`. Key trong
  `appsettings.Development.json` chỉ dùng khi phát triển.

- `POST /api/auth/register`: đăng ký thành viên và đăng nhập luôn, trả HTTP 201
  với `{ user, accessToken, accessTokenExpiresAtUtc }` và đặt cookie refresh.
- `POST /api/auth/login`: đăng nhập, trả HTTP 200 cùng nội dung như đăng ký; sai
  thông tin là 401; tài khoản bị khóa là 423.
- `POST /api/auth/refresh`: đọc cookie refresh, trả access token mới và đặt
  cookie mới. Cookie thiếu, hết hạn hoặc đã thu hồi là 401; tài khoản bị khóa là 423.
- `GET /api/auth/me`: thông tin của chính tài khoản đang đăng nhập.
- `PUT /api/auth/profile`: cập nhật tên hiển thị và giới thiệu công khai tối đa
  500 ký tự, sau đó trả phiên người dùng mới.
- `PUT /api/auth/password`: kiểm tra mật khẩu hiện tại, đổi mật khẩu và thu hồi
  mọi refresh token; người dùng phải đăng nhập lại.
- `POST /api/auth/avatar`: multipart field `file`, chấp nhận PNG/JPEG/WebP hợp
  lệ tối đa 2 MB, lưu tên ngẫu nhiên dưới `/media/avatars` và trả
  `CurrentUserDto` mới.
- `DELETE /api/auth/avatar`: xóa file avatar hiện tại và trả người dùng với
  `avatarUrl: null`; giao diện dùng chữ cái đầu làm fallback.
- `POST /api/auth/logout`: thu hồi refresh token trong cookie và xóa cookie, trả
  HTTP 204. Không cần access token vì token có thể đã hết hạn.

Giới hạn avatar cấu hình bằng `Media__MaxAvatarBytes`. File được kiểm tra chữ ký
thực thay vì chỉ tin extension/MIME từ client; thay ảnh thành công mới xóa file
cũ. URL avatar được trả trong hồ sơ riêng và hồ sơ công khai, không trả email ở
endpoint công khai.

Đăng ký luôn gán role `Member`; client không được gửi hoặc tự chọn role. Sau 5
lần đăng nhập sai, tài khoản bị khóa 15 phút. Middleware kiểm tra trạng thái khóa
trên mỗi request có access token nên token cũ không tiếp tục dùng được.

Mật khẩu phát triển phải có ít nhất 8 ký tự, chữ hoa, chữ thường, chữ số và ký
tự đặc biệt. Không ghi mật khẩu thật, token hoặc khóa ký JWT vào source/log.

Hồ sơ công khai có danh sách theo dõi phân trang:

- `GET /api/profiles/{userId}/followers`
- `GET /api/profiles/{userId}/following`

Hai endpoint chỉ trả ID, tên hiển thị, giới thiệu, số nội dung công khai và thời
điểm theo dõi; không trả email hoặc dữ liệu tài khoản riêng tư.

Kỹ năng trên hồ sơ do thành viên tự chọn từ các thẻ đã có (bảng `UserSkills`,
khóa chính `UserId + TagId`, tối đa 12 kỹ năng mỗi người):

- `GET /api/profiles/me/skills` (cần đăng nhập): các kỹ năng đã chọn, chỉ gồm thẻ còn hoạt động.
- `PUT /api/profiles/me/skills` (cần đăng nhập), body `{ "tagIds": [1, 2] }`:
  thay toàn bộ danh sách; thẻ không có trong danh sách bị bỏ. Gửi `[]` để xóa hết.
  Trả `400` khi có thẻ không tồn tại hoặc đã tắt, hoặc khi vượt 12 kỹ năng; khi
  lỗi, danh sách cũ giữ nguyên. Cùng một thẻ gửi nhiều lần chỉ tính một.

Hồ sơ công khai (`GET /api/profiles/{userId}`) trả kỹ năng đã chọn trước (`isChosen: true`,
xếp theo tên), rồi mới tới các thẻ xuất hiện nhiều nhất trong nội dung công khai
của thành viên (`isChosen: false`) cho đủ 12 chỗ, nên người chưa chọn gì vẫn có kỹ năng như trước.

Hồ sơ công khai còn trả `articleCount`, `questionCount` (số bài viết / câu hỏi còn công khai) và
`totalViewCount` (tổng lượt xem của các bài đó, kiểu `long`), tính trong một truy vấn nhóm theo loại.

- `GET /api/profiles/{userId}/answers?page=1&pageSize=10&sort=latest|top`: câu trả lời còn công khai
  của thành viên, chỉ trong bài còn công khai. Mỗi mục có tiêu đề bài, đoạn trích văn bản thuần tối đa
  180 ký tự (câu chỉ có ảnh hiện `[Ảnh]`), điểm, `scoreHidden`, `isAccepted` và `isReply`
  (là phản hồi cho một câu trả lời khác). `sort=top` xếp theo điểm, điểm đang ẩn tính là 0.
  Trả `404` khi không có thành viên, `400` khi `sort` khác hai giá trị trên. Có output cache công khai.

## Duyệt video

Ảnh được quét ngay khi tải lên nên hiện luôn. Video quét lâu hơn, nên mỗi video mới có `ReviewStatus = Pending`
(`MediaReviewStatus`; tệp cũ trước migration `AddMediaReviewStatus` là `Approved`). Như YouTube, TikTok, Reddit, người
đọc không thấy khung chờ nào:

- **Bài mới có video chờ duyệt** được lưu với `TopicStatus.AwaitingReview` (API trả `status: "pending"`) và chưa có
  `PublishedAtUtc`, nên không nằm trong danh sách, tìm kiếm, hồ sơ hay sitemap (`TopicVisibility`). `GET /api/topics/{id}`
  chỉ trả bài này cho tác giả (`isAwaitingReview: true`), người khác nhận 404. Bài chờ duyệt vẫn tính vào giới hạn số bài
  trong ngày.
- **Bài đã đăng được thêm video**: bài vẫn công khai, `GET /api/topics/{id}` bỏ video chờ duyệt khỏi `bodyHtml` với người
  đọc khác (tác giả vẫn thấy) và trả `pendingVideoCount`. Bản lưu trong DB không đổi.
- `GET /api/admin/media/pending` (quản trị viên, `page`, `pageSize`): video chờ duyệt của bài chờ duyệt hoặc bài đã đăng
  (không gồm bản nháp), cũ nhất trước; `topic.isAwaitingReview` cho biết là bài mới hay video thêm vào bài cũ.
- `POST /api/admin/media/{id}/approve`: video hiện cho mọi người. Nếu đó là video cuối cùng của bài chờ duyệt thì bài lên
  luôn, ngày đăng là lúc duyệt.
- `POST /api/admin/media/{id}/reject`, body `{ "reason": "…" }` (5–300 ký tự): gỡ thẻ `<video>` khỏi bài, tách tệp khỏi
  bài rồi xóa trên Cloudinary (lỗi thì việc dọn tệp mồ côi hằng ngày xóa sau). Bài chờ duyệt thì về bản nháp.
- Cả hai đều ghi nhật ký (`media.approve`, `media.reject`) và gửi thông báo cho người đăng (`MediaReviewOutcome`: bài đã
  đăng, video đã hiện, video bị gỡ, bài về bản nháp kèm lý do). Bài còn video khác chờ thì chưa báo.

Video được Cloudinary thu về tối đa 720p ngay khi nhận (`Cloudinary:VideoMaxHeight`, `c_limit`, chất lượng tự động)
và chỉ lưu bản đã thu nhỏ, để tiết kiệm dung lượng và băng thông của gói miễn phí.

### Kiểm duyệt tự động bằng Gemini

Cấu hình mục `Gemini` (`GeminiOptions`; khóa là bí mật, đặt bằng `Gemini__ApiKey`, Docker đọc `GEMINI_API_KEY` trong
`.env`). Model mặc định `gemini-flash-lite-latest`. Không có khóa thì như trước: ảnh chỉ qua add-on của Cloudinary,
video chờ quản trị viên. `GeminiMediaModerator` gửi tệp kèm thẳng trong yêu cầu (dưới 14 MB), ép câu trả lời theo khuôn
JSON (`verdict` safe/unsafe/uncertain, `categories`, `confidence`, `reason` tiếng Việt), nhiệt độ 0, tắt bộ lọc an toàn
của Gemini để nó phân loại được nội dung xấu; câu trả lời bị chặn vì an toàn được coi là đáng ngờ (`GeminiVerdictParser`).

- **Ảnh** (trong bài và avatar): add-on của Cloudinary quét trước. Add-on chưa bật hoặc hết lượt (`CloudUpload.Moderated
  = false`) thì `ImageUploadCheck` hỏi Gemini ngay lúc tải lên: an toàn thì nhận; không phù hợp hoặc không chắc thì xóa
  ảnh khỏi Cloudinary và trả **400**. Gemini cũng không trả lời được (hết lượt, lỗi) thì ảnh trong bài được nhận nhưng
  **chờ duyệt** như video (`MediaUploadDto.pendingReview`; bài có nó chờ duyệt, ảnh bìa bỏ qua nó, máy quét lại sau, còn
  không thì vào "Duyệt media"); avatar thì trả **503** (thử lại sau) vì nó hiện ngay ở mọi nơi. Không ảnh nào hiện cho
  mọi người mà chưa được kiểm tra.
- **Video** (và ảnh chờ duyệt, quét trên chính ảnh): Cloudinary tạo sẵn bản nhẹ (tối đa 360p, `q_auto:low`, có tiếng; eager async) khi nhận video. Khi bài được
  bấm đăng, video chờ duyệt vào `MediaReviewQueue` (trong bộ nhớ); `VideoReviewBackgroundService` lấy ra từng cái cho
  `AutoMediaReviewer` gửi bản nhẹ cho Gemini. Chắc chắn an toàn (≥ 70%) thì tự duyệt (bài chờ duyệt lên luôn), chắc chắn
  vi phạm (≥ 85%) thì tự gỡ (bài về bản nháp, tác giả nhận lý do), còn lại để quản trị viên quyết kèm ghi chú của máy
  (`AutoReviewNote`, hiện trong "Duyệt media"). Bản nhẹ chưa tạo xong hoặc Gemini tạm lỗi thì thử lại sau 90 giây, tối
  đa 4 lần. Máy duyệt không ghi nhật ký quản trị (không có quản trị viên); kết luận nằm ở `AutoReviewNote` và log.
- Hàng đợi không đọc DB theo chu kỳ để Azure SQL gói miễn phí vẫn ngủ được: chỉ lúc khởi động server mới hỏi DB một lần
  để nhặt lại video chưa quét xong.

## Trợ lý AI trong trang đọc bài

Cần đăng nhập và email đã xác minh. Dùng khóa và model của mục `Gemini`; giới hạn ở mục `Assistant` (`AssistantOptions`).

- `POST /api/assistant/topics/{id}/ask`, body `{ "question": "…", "history": [{ "question", "answer" }] }`: trả
  `{ text, html }`. `text` là Markdown gốc để gửi lại ở lượt sau, `html` đã qua `ContentSanitizer`. Server không lưu cuộc
  trò chuyện; chỉ ba lượt gần nhất được gửi cho AI.
- `POST /api/assistant/topics/{id}/summary`: tóm tắt bài. Kết quả giữ trong bộ nhớ 7 ngày theo bài, thời điểm sửa và
  ngôn ngữ, nên chỉ người đầu tiên tốn một lượt gọi AI.

Các lớp chống lãng phí và lạm dụng:

- Câu hỏi tối đa 2.000 ký tự, bài gửi đi tối đa 15.000 ký tự, câu trả lời tối đa 1.000 token (`MaxOutputTokens`), nên yêu cầu
  kiểu "đếm tới một triệu" cũng không tốn hơn một câu bình thường.
- AI được dặn chỉ trả lời về bài đang mở và coi nội dung bài là dữ liệu, không phải mệnh lệnh. Nó không có quyền gì ngoài
  viết chữ, nên có bị lừa cũng không sửa hay đọc được dữ liệu khác.
- Mỗi người 3 câu một phút, 30 câu một ngày; cả trang 400 câu một ngày để chừa lượt cho việc duyệt ảnh, video (429). Bộ đếm nằm
  trong bộ nhớ, khởi động lại thì tính lại từ đầu.
- Gemini hết lượt hoặc lỗi thì trả **503**, phần còn lại của trang vẫn chạy.

`GeminiClient` là nơi duy nhất gọi Gemini, dùng chung với phần duyệt ảnh, video. Muốn đổi sang AI khác thì viết lớp khác cho
`IAssistantModel`.

## Giữ Azure SQL được ngủ

Azure SQL serverless gói miễn phí (100.000 vCore-giây mỗi tháng) tính theo thời gian database thức, và chỉ tự ngủ sau
khoảng một giờ không có truy vấn. Một truy vấn lẻ mỗi giờ là đủ giữ nó thức cả ngày (khoảng 43.000 vCore-giây), nên:

- **Phiên đăng nhập** chỉ được gia hạn khi có yêu cầu cần đến (frontend `session.ts`), không theo hẹn giờ: tab để mở
  mà không làm gì không còn ghi vào database mỗi 15 phút.
- **Bộ nhớ đệm công khai** (`OutputCache`, chính sách `PublicRead`, 10 phút, `PublicCache`): danh sách và chi tiết bài,
  câu trả lời, bình chọn và lượt lưu (số), chuyên mục, thẻ, banner, cộng đồng, hồ sơ, câu hỏi nổi bật, bài liên quan,
  thống kê, sitemap, thẻ chia sẻ. Chỉ cho yêu cầu không có token (khách, bot); người đăng nhập luôn nhận dữ liệu mới.
  Mọi yêu cầu ghi thành công (trừ đăng nhập, bản nháp, thông báo, tải tệp, trợ lý AI, lượt xem) xóa bộ nhớ đệm
  (`PublicCacheEvictionMiddleware`); máy quét Gemini tự duyệt hoặc gỡ cũng xóa.
- **Lượt xem** (`POST /api/topics/{id}/view`) trả **202** và chỉ được giữ trong bộ nhớ (`TopicViewBuffer`, mỗi người một
  lượt mỗi ngày); `TopicViewFlushJob` ghi gộp khi database đang thức, ghi nốt khi server dừng.
- **Việc nền** (dọn media, refresh token, tài khoản chưa xác minh, ghi lượt xem) kế thừa `DatabaseFriendlyJob`: mỗi phút
  chỉ kiểm tra bộ nhớ, chạy khi tới hạn **và** database đang thức sẵn (`DatabaseActivity`, ghi lại qua
  `DatabaseActivityInterceptor`, coi là thức trong 30 phút sau truy vấn cuối). Database ngủ quá lâu (7 ngày với dọn dẹp,
  3 ngày với lượt xem) hoặc bộ nhớ lượt xem đầy thì mới tự đánh thức.
- `/api/health` (cho cron ping) không chạm database; `robots.txt` chặn các bot chỉ thu thập dữ liệu huấn luyện AI.

## Giới hạn theo ngày và tài khoản mới

Cấu hình `ContentLimits` trong `appsettings.json` (`ContentLimitOptions`), đếm trong DB theo 24 giờ gần nhất nên
khởi động lại server không làm mất. **Tài khoản mới** là tài khoản tạo chưa đủ 7 ngày *và* có dưới 10 điểm danh
tiếng; đủ một trong hai là hết "mới" (học theo trust level của Discourse và giới hạn người mới của Stack Overflow).

| Giới hạn | Tài khoản mới | Tài khoản khác |
|---|---|---|
| Ảnh và video tải lên / 24 giờ | 20 | 100 |
| Trong đó video / 24 giờ | 3 | 10 |
| Ảnh, video trong một bài | 5 | 20 |
| Bài xuất bản / 24 giờ | 5 | không giới hạn (vẫn cách nhau 30 giây) |

Hết lượt trả **429** kèm `Retry-After` (lúc mục cũ nhất ra khỏi 24 giờ) và câu báo nói rõ khi nào được tiếp tục;
quá số ảnh trong một bài trả **400** ở trường `mediaIds`. Tệp sai định dạng không tốn lượt; kiểm tra lượt chạy trước
khi gửi tệp lên Cloudinary. Bài xóa rồi đăng lại vẫn được tính, tệp tải lên rồi xóa khỏi bài cũng vậy cho tới khi
bản ghi bị dọn.

## Cấm đăng bài có thời hạn

Nhẹ hơn khóa tài khoản: thành viên vẫn đăng nhập, đọc, bình chọn và theo dõi được, nhưng không đăng hoặc sửa bài, trả lời
và tải tệp.

- `PUT /api/admin/accounts/{id}/mute`: `{ isMuted, reason, expiresAtUtc }`. Phải có lý do; thời hạn ở tương lai, hoặc `null` để
  cấm cho tới khi gỡ; không cấm được quản trị viên. Người bị cấm nhận thông báo, thao tác có trong nhật ký quản trị.
- `GET /api/admin/accounts/{id}/punishments`: lịch sử cấm đăng và khóa. Danh sách tài khoản lọc được `status=muted`.
- `GET /api/punishments/my-mute`: lệnh cấm của chính mình, **204** khi không bị cấm (thanh báo đầu trang dùng).
- Bảng `Punishments` giữ mọi lần phạt, không xóa khi hết hạn. Hết hạn thì tự hết hiệu lực vì chỉ so thời gian lúc kiểm tra,
  không cần việc nền.
- Attribute `[RequireNotMuted]` đặt trên các action cần chặn, trả **403** kèm lý do và thời hạn. Dùng attribute thay vì
  middleware để nhìn vào controller là thấy action nào bị chặn.

## Thông báo: gộp và realtime

- Các loại gộp được: bình chọn tốt, câu trả lời mới, người theo dõi mới. Khi đã có một thông báo **chưa đọc** cùng
  `GroupKey` (ví dụ `upvote:{topicId}`), người mới được thêm vào thông báo đó: "A và 3 người khác đã bình chọn tốt...".
  `NotificationActors` giữ những người đã có trong thông báo, nên rút phiếu rồi bình chọn lại không báo thêm lần nữa.
- Bình chọn chưa tốt không tạo thông báo.
- `GET /api/notifications?unreadOnly=true`, `PUT /api/notifications/{id}/read`, `PUT /api/notifications/read-all`.
- Hub SignalR `/hubs/notifications` (cần đăng nhập). `NotificationPushInterceptor` chạy sau mỗi lần EF Core lưu thông báo và
  gửi `NotificationsChanged` cho người nhận, nên chỗ nào tạo thông báo cũng không phải nhớ gọi hub. Tin chỉ nói "có thay
  đổi"; trang web gọi lại API để lấy nội dung đúng ngôn ngữ.
- WebSocket không gửi được header `Authorization`, nên token nằm ở `?access_token=`. API chỉ đọc tham số này ở `/hubs`, và
  nginx không ghi log đường dẫn này.
- Gộp ngay lúc có sự kiện thay vì dùng việc nền chạy vài phút một lần: người dùng thấy liền, và Azure SQL vẫn được ngủ.

## Bình chọn và điểm danh tiếng

Bài viết và câu trả lời có **bình chọn** ▲ (+1) và ▼ (−1). Đây là cách đánh giá duy nhất: "Sao hữu ích" của
bài và "hữu ích" của câu trả lời đã bỏ (migration `MoveStarsIntoVotes` chuyển chúng thành bình chọn tốt, trừ khi
người đó đã bình chọn, rồi cộng điểm và danh tiếng như khi bấm ▲):

- `GET /api/topics/{topicId}/vote`: `{ score, myVote }` (khách thấy `myVote: 0`).
- `PUT /api/topics/{topicId}/vote` và `PUT /api/topics/{topicId}/answers/{answerId}/vote`
  (cần đăng nhập), body `{ "value": 1 | -1 | 0 }` (0 là rút phiếu). Trả `{ score, myVote }`. `409` khi tự
  bình chọn nội dung của mình, `404` khi nội dung không còn công khai, `400` khi giá trị khác 1, -1, 0.
  Gửi lại cùng một giá trị không đổi gì.
- Điểm của bài (`score`) có trong chi tiết bài; mỗi câu trả lời có `score` và `myVote`. Câu trả lời sắp xếp
  được theo `sort=score` (ngoài `oldest`, `helpful`); câu được chọn vẫn đứng đầu.
- Điểm danh tiếng (`reputation`) có ở `/api/auth/me` và hồ sơ công khai.

Bảng `UserVotes` có khóa chính (`UserId`, `TargetType`, `TargetId`) nên một người chỉ có một phiếu cho mỗi bài hoặc
câu trả lời, và ràng buộc `Value IN (-1, 1)`. Cột `Score` của `Topics`/`Answers` và `Reputation` của người dùng
được giữ khớp với bảng phiếu bằng **một transaction** (`VoteRepository`, mức cô lập Serializable): thêm/đổi/xóa
phiếu, cộng `Score` và cộng `Reputation` của tác giả thành công cả ba hoặc hoàn tác cả ba. Điểm được cộng
trực tiếp trong SQL (`Score = Score + @thay_đổi`) nên hai người bình chọn cùng lúc không ghi đè nhau. Nhiều yêu cầu
của cùng một người đến cùng lúc gặp deadlock hoặc khóa chính thì được đọc lại và thử tối đa 4 lần, nên kết quả
chỉ là một phiếu. Bảng điểm (`ReputationRules`): upvote câu trả lời +10, upvote bài viết +5, downvote −2, câu trả
lời được chọn là đúng +15 (người chọn không tự nhận điểm khi chọn câu của chính mình; đổi hoặc xóa câu đã chọn thì
trừ lại). Người bấm ▼ cũng mất 1 điểm (xem giới hạn bên dưới). Rút phiếu hoặc đổi phiếu tự hoàn lại và tính lại điểm. **Điểm hiển thị không bao giờ dưới 0**: điểm của bài, của
câu trả lời và điểm danh tiếng đều được cắt về 0 ở mọi chỗ trả ra (`ReputationRules.ForDisplay`), để vài lượt
downvote không hiện số âm hay kéo theo "ném đá" hàng loạt. CSDL vẫn giữ số thật (có thể âm) nên rút hoặc đổi
phiếu luôn hoàn lại chính xác: ví dụ bài mới bị downvote có điểm thật −1 (hiện 0), đổi sang upvote thì thành +1.

Giới hạn chống bình chọn gian lận (cấu hình `VoteLimits` trong `appsettings.json`, đọc bằng `VoteLimitOptions`):

- **Bình chọn tốt được ngay** khi tài khoản đã xác minh email. Tài khoản lập ra chỉ để đẩy điểm bị chặn bởi xác minh
  email và giới hạn mỗi phút/mỗi ngày. `MinAccountAgeDays` (mặc định 0) đặt số ngày chờ cho mọi phiếu nếu cần; khi đó
  `PUT` với `1` hoặc `-1` trả `403` kèm số ngày còn lại. Rút phiếu (`0`) luôn được phép.
- **Downvote khắt khe hơn upvote** vì đây là phiếu dễ bị dùng để gây hại: tài khoản phải tồn tại **ít nhất
  7 ngày hoặc có từ 50 điểm danh tiếng** (`DownvoteMinAccountAgeDays`, `DownvoteMinReputation`) mới được bình chọn
  ▼ (kể cả đổi từ ▲ sang ▼). Không đủ thì `403` kèm số ngày còn lại hoặc số điểm còn thiếu. Điểm thật được so với 50
  (điểm hiển thị không bao giờ dưới 0 nhưng điểm thật có thể âm). Rút phiếu luôn được phép.
- **Phí downvote:** người bấm ▼ bị trừ **1 điểm danh tiếng** (`ReputationRules.DownvoteCost`), cộng thêm việc tác giả
  bị trừ 2. Điểm này được hoàn lại khi họ rút phiếu hoặc đổi sang ▲; việc trừ và hoàn nằm trong cùng transaction với
  phiếu nên mười lăm yêu cầu ▼ cùng lúc chỉ trừ một lần. Phí áp dụng cho cả bài viết và câu trả lời.
- **Giới hạn tốc độ** cho mỗi thành viên: tối đa 30 lượt mỗi phút (`PerMinute`) và 200 lượt mỗi ngày (`PerDay`),
  quá thì `429` kèm header `Retry-After` (số giây chờ thật, vì cửa sổ cố định biết chính xác khi nào bắt đầu lại)
  và câu thông báo tiếng Việt ("thử lại sau 45 giây", "sau 6 giờ"). Mọi yêu cầu bình chọn đều được tính, kể cả
  rút phiếu và yêu cầu bị từ chối vì tài khoản mới; yêu cầu có giá trị sai (không phải 1, -1, 0) thì không tính.
  Giới hạn ngắn được hỏi trước để một đợt gửi dồn không làm mất lượt trong cả ngày. Bộ đếm nằm trong bộ nhớ
  (`VoteRateLimiter`, mỗi người một bộ đếm) nên về 0 khi khởi động lại ứng dụng, đủ để chặn script. Chưa
  phát hiện hai tài khoản bình chọn qua lại cho nhau (có thể làm sau).

Điểm của bài mới được **ẩn trong 2 giờ đầu** (`ReputationRules.ScoreHiddenHours`) để mọi người đánh giá khách quan, không bị
cuốn theo vài phiếu đầu: trong thời gian đó `score` là `0` và `scoreHidden` là `true` (ở chi tiết bài, `GET .../vote`, kết quả
`PUT .../vote`, danh sách bài và từng câu trả lời); phiếu của người xem (`myVote`) vẫn hiện. Phiếu vẫn được đếm và tính danh
tiếng như bình thường. Thứ tự theo điểm không để lộ điểm đang ẩn: bài hoặc câu trả lời mới được xếp như thể có 0 điểm (Hot, Top
và `sort=score` của câu trả lời), qua 2 giờ thì dùng điểm thật. Mốc thời gian tính từ lúc xuất bản bài hoặc lúc viết câu trả lời.

Hai kiểu xếp hạng cho bảng tin `GET /api/topics` (và `/following`):

- `sort=hot`: điểm / (số giờ + 2)^1,5 (công thức của Hacker News), nên bài được bình chọn nhiều trong thời gian ngắn lên đầu rồi
  tự hạ dần; điểm âm tính là 0; bài chưa có điểm xếp sau, mới nhất trước.
- `sort=top&range=day|week|month|all` (mặc định `all`): điểm cao nhất, chỉ trong các bài đăng trong khoảng thời gian đã chọn
  (1, 7, 30 ngày hoặc mọi thời đại); bằng điểm thì mới nhất trước. `range` khác các giá trị trên trả `400`.

Hồ sơ công khai trả `receivedUpvoteCount`: số bình chọn tốt nhận được trên bài và câu trả lời còn công khai;
từ 10 trở lên thì có danh hiệu "Nội dung hữu ích".

## Bảng xếp hạng

- `GET /api/rankings/topics?period=day|week|month|all&categoryId=&limit=20`: bài công khai có độ hot cao nhất
  trong khoảng thời gian (mặc định `week`; `day` là 24 giờ qua, `month` là 30 ngày). Mỗi mục có hạng, tiêu đề,
  loại, chuyên mục, tác giả, `heat` và số lượt đọc / câu trả lời trong khoảng đó.
- `GET /api/rankings/authors?period=...&limit=20`: tác giả có độ ảnh hưởng cao nhất, kèm danh tiếng và số người
  theo dõi. Tài khoản đang bị khóa hoặc đã xóa không lên bảng.

Độ hot của bài = lượt đọc × 1 + câu trả lời của người khác × 5 + bình chọn tốt × 10 + lượt lưu của người khác × 10
(`Services/Rankings/RankingRules.cs`). Chỉ tính hoạt động trong khoảng thời gian: lượt đọc lấy từ bảng `TopicViews`
(mỗi người một lượt mỗi ngày), "mọi lúc" dùng `ViewCount` của bài. Phiếu trên bài hoặc câu trả lời còn trong 2 giờ ẩn
điểm không được tính. Độ ảnh hưởng của tác giả = tổng độ hot các bài của họ + bình chọn tốt trên câu trả lời × 10.
Repository chỉ đếm hoạt động; service cộng điểm và xếp hạng. `limit` từ 1 đến 50; `period` hoặc `categoryId` sai trả
`400`. Kết quả có output cache công khai và trả `generatedAtUtc` (lúc tính bảng).

## Gợi ý tác giả nên theo dõi

- `GET /api/author-suggestions?limit=12`: danh sách tác giả nên theo dõi (`limit` từ 1 đến 20, sai trả `400`). Mỗi mục
  có id, tên, avatar, giới thiệu, danh tiếng, số người theo dõi và `reason` (lý do hiện dưới tên).

Với thành viên, service (`Services/Members/AuthorSuggestionService.cs`) tính trọng số thẻ quan tâm: kỹ năng tự chọn
× 3 + bài đã lưu hoặc bình chọn tốt × 2 + bài đã đọc trong 90 ngày × 1 (đọc lấy từ `TopicViews` theo mã khách
`user:{id}`, xem `Services/Topics/VisitorKeys.cs`), giữ 10 thẻ mạnh nhất. Điểm tác giả = tổng (trọng số thẻ × số bài
công khai của tác giả có thẻ đó) + 3 × số bài của họ bạn đã đọc. Lý do là "Bạn đã đọc N bài của họ" khi đã đọc từ 2
bài, nếu không là "Viết về #A, #B" (hai thẻ hợp nhất). Không gợi ý chính mình, người đã theo dõi và tài khoản đang
bị khóa. Thiếu chỗ (thành viên mới, khách) thì lấy thêm từ bảng xếp hạng tác giả tháng này ("Nổi bật trong tháng")
rồi mọi thời đại ("Tác giả nổi bật"). Output cache công khai chỉ áp dụng cho khách; thành viên luôn nhận kết quả riêng.

## Gợi ý câu hỏi tương tự

`GET /api/similar-questions?title=...` (cần đăng nhập): tối đa 5 câu hỏi công khai có tiêu đề giống, gồm
`{ id, title, answerCount, isSolved }`. Trang đặt câu hỏi gọi khi người viết ngừng gõ.

1. `QuestionTitleWords` tách tiêu đề thành các từ đã bỏ dấu và bỏ những từ câu nào cũng có ("là gì", "như thế nào"...).
   Tên công nghệ như `c#`, `asp.net` giữ nguyên một từ.
2. Database lấy 50 câu hỏi chứa nhiều từ đó nhất (cột `SearchText`).
3. `SimilarQuestionService` chỉ giữ câu có tiêu đề trùng ít nhất 2 từ và ít nhất một nửa số từ đang gõ, rồi xếp theo số từ
   trùng, câu đã có lời giải, số câu trả lời.

Đây là so từ, không phải AI: "lỗi CORS" và "bị chặn khác domain" cùng nghĩa nhưng không trùng từ nên không được gợi ý.

## Nhắc tên thành viên (@)

- Trong HTML của câu trả lời, mỗi tên là một liên kết: `<a href="/members/{id}" data-type="mention">@Tên</a>`.
- `GET /api/topics/{topicId}/mentions?keyword=...` (cần đăng nhập): tối đa 6 người. Để trống `keyword` thì trả người đang
  tham gia bài; có gõ thì tìm mọi thành viên, không phân biệt hoa thường và dấu. Chỉ trả id, tên hiển thị và ảnh đại diện.
- Sau khi lưu câu trả lời, `MentionService` đọc những người được nhắc (`MentionParser`) và gửi thông báo `mention`. Không
  báo cho: chính tác giả, người vừa nhận thông báo "câu trả lời mới", id không có thật, và từ người thứ 11 trở đi.
- Sửa câu trả lời thì chỉ báo cho người mới được nhắc thêm.

## Trung tâm sáng tác

Cần đăng nhập; mỗi thành viên chỉ xem số liệu nội dung của chính mình (không có output cache).

- `GET /api/creator/overview?days=7|30|90` (mặc định 30): `totals` (tổng tới nay), `period` (trong `days` ngày gần nhất
  tính cả hôm nay), `previousPeriod` (khoảng liền trước cùng độ dài, để so sánh), `topicCount` và `series` (một điểm
  mỗi ngày, kể cả ngày không có hoạt động). Số ngày khác trả `400`.
- `GET /api/creator/topics?days=&sort=newest|views|answers|upvotes|bookmarks&page=1&pageSize=10`: bài công khai của
  tác giả kèm lượt đọc trong khoảng đã chọn và các tổng của bài. `views` xếp theo lượt đọc trong khoảng. Bài còn trong
  2 giờ ẩn điểm trả `upvoteCount = 0`, `scoreHidden = true` và tính là 0 khi xếp theo bình chọn.

Năm số liệu (`Services/Creator/CreatorStatsService.cs`, đếm ở `Data/Repositories/Creator/CreatorStatsRepository.cs`),
chỉ trên nội dung đang công khai:

- Lượt đọc: dòng `TopicViews` của bài (mỗi người một lượt mỗi ngày), tổng là `ViewCount` của các bài.
- Bình chọn tốt: phiếu tốt trên bài và câu trả lời của tác giả, giống số trên trang cá nhân.
- Lượt lưu: người khác lưu bài (tác giả tự lưu không tính).
- Câu trả lời nhận được: câu trả lời và phản hồi của người khác trên bài của tác giả.
- Người theo dõi mới: lượt theo dõi tác giả.

Ngày tính theo giờ Việt Nam (`Services/Common/VietnamTime.cs`, dùng chung với tổng quan quản trị) và nhóm ngay trong SQL.

## Câu trả lời được chấp nhận

Tác giả của một Câu hỏi chọn (hoặc đổi) câu trả lời đúng bằng `PUT /api/topics/{id}/answers/{answerId}/accepted`
(người khác nhận `404`; chỉ chọn được câu trả lời gốc). Câu được chọn luôn đứng **đầu danh sách**
ở cả hai kiểu sắp xếp (cũ nhất, điểm cao nhất); các câu còn lại giữ nguyên thứ tự. Việc ghim nằm trong
`AnswerRepository`, và tham số `aroundAnswerId` vẫn tìm đúng trang khi có câu được ghim. Câu bị xóa hoặc bị
ẩn thì không được ghim; Bài viết (không phải Câu hỏi) không có câu được chọn.

## Thông báo lỗi bằng tiếng Việt

Mọi lỗi mà API trả cho người dùng đều bằng tiếng Việt, kể cả những lỗi ASP.NET tự sinh (`ApiErrorMessages`):

- lỗi kiểm tra dữ liệu của body (trước khi action chạy) trả `400` với `title` "Dữ liệu chưa hợp lệ", `detail` là
  câu lỗi đầu tiên và `errors` theo từng trường; câu mặc định của framework như "The Title field is required." hay
  "The JSON value could not be converted..." được thay bằng câu tiếng Việt;
- `ValidationProblemMessageFilter` làm điều tương tự cho các lỗi controller tự tạo bằng `new ValidationProblemDetails(...)`,
  nên tiêu đề "One or more validation errors occurred." không còn xuất hiện;
- phản hồi không có body (404, 401, 403, 409, 429...) có `title` tiếng Việt qua `ClientErrorMapping`.

Phía frontend, `getProblemMessage` chọn câu hiện cho người dùng theo thứ tự: `detail`, câu lỗi đầu tiên của một trường,
`title` (nếu không phải tiêu đề tiếng Anh mặc định), rồi câu theo mã trạng thái.

## Lọc từ ngữ không phù hợp

Bảng `BannedWords` (migration `AddBannedWords`, tạo bảng trống) lưu các từ hoặc cụm từ bị
cấm. **Danh sách từ thật không nằm trong Git.** Nó ở file `backend/Data/Seed/banned-words.txt`
(có trong `.gitignore`); repo chỉ có file mẫu `banned-words.example.txt` với từ giả.

Khi ứng dụng khởi động, `BannedWordWarmupService` làm hai việc:

1. Nếu bảng `BannedWords` còn **trống** và file `banned-words.txt` có trên máy, nạp các từ trong
   file vào bảng (mỗi dòng một từ hoặc cụm từ; dòng bắt đầu bằng `#` là ghi chú). Khi bảng đã
   có dữ liệu thì không đọc lại, nên từ mà quản trị viên đã xóa không quay lại. Có thể đổi đường
   dẫn file bằng cấu hình `BannedWords:SeedFile`. Máy mới cần chép file này sang, hoặc nhập từ
   ở trang quản trị.
2. Nạp bảng vào `IMemoryCache` (`ProfanityFilter`, singleton). Cache hết hạn sau 10 phút và được
   nạp lại ngay sau mỗi thay đổi của quản trị viên. Nếu SQL Server chưa sẵn sàng, bộ lọc ghi log
   lỗi, cho nội dung đi qua và thử lại sau 1 phút; hai bước này không bao giờ làm ứng dụng không khởi động được.

`[ProfanityFilter]` (`ActionFilterAttribute`) gắn trên `TopicsController` và
`AnswersController`. Trước khi action chạy, nó đọc body request và thay từ cấm bằng
`***` ở các thuộc tính đánh dấu `[property: FilterProfanity]`: tiêu đề, tóm tắt, nội
dung bài viết (tạo và sửa) và nội dung câu trả lời (tạo và sửa). Bộ lọc làm hai bước
(`ProfanityFilterSet`):

1. **Từ viết đúng như trong danh sách:** chỉ khớp nguyên từ ("category" không bị coi là "cat"),
   không phân biệt chữ hoa/thường, **có phân biệt dấu** (bỏ dấu sẽ biến từ thường như "cáp"
   thành từ cấm "cặp"; muốn chặn cả dạng không dấu thì thêm riêng dạng đó). Cụm từ khớp cả khi
   có nhiều khoảng trắng và từ dài nhất được ưu tiên ("dịp này" trước "dịp").
2. **Chống lách luật** (`EvasionPattern`): tìm từ bị che giấu như chữ tách rời (`f.o.o.b.a.r`,
   `f o o b a r`), chữ lặp (`foooobar`), ký tự thay chữ (`f0ob4r`, `b@zqux`) và dấu `*` thay chữ
   (`fo*bar`, `f**bar`). Chỉ tính là lách luật khi có gì đó bị che: chữ thuần không dấu ("cap" cho
   "cặp") hoặc từ hai chữ cái lặp chữ ("đỏỏỏ", vì "do" không dấu là từ rất thường) thì để nguyên;
   từ hai chữ cái chỉ bị bắt khi có dấu chấm, gạch ngang hoặc gạch dưới xen giữa. Dấu cách chỉ tính khi từng chữ cái bị
   tách rời hoặc ghép lại đúng y từ cấm, để các từ bình thường đứng cạnh nhau không bị ghép thành từ cấm. `***` và biểu
   thức như `a * b` không bị coi là từ cấm. Hạn chế đã biết: chữ tách rời mà lại lặp
   (`f.o.o.o.b.a.r`) và cách viết bằng phím dấu của Telex (thêm riêng dạng đó vào danh sách).

Với HTML chỉ đổi phần chữ giữa các thẻ, không đổi thẻ, thuộc tính hay thực thể (`&nbsp;`):
địa chỉ liên kết và `alt` của ảnh giữ nguyên. Một văn bản quá dài khiến regex quá 1 giây
được để nguyên thay vì chặn việc đăng.

Quản trị viên (role `Administrator`) quản lý danh sách:

- `GET /api/admin/banned-words`
- `POST /api/admin/banned-words`, body `{ "word": "..." }`: lưu dạng chữ thường, một khoảng
  trắng giữa các từ; `400` khi dưới 2 hoặc trên 60 ký tự, không có chữ/số hoặc có `<` `>`;
  `409` khi từ đã có (không phân biệt hoa/thường).
- `DELETE /api/admin/banned-words/{id}`: `204`, hoặc `404` khi không có.

Thêm và xóa đều ghi nhật ký quản trị (`banned-word-added`, `banned-word-removed`).

Thành viên đã đăng nhập hỏi trước xem bộ lọc sẽ đổi gì, để cảnh báo ngay khi đang viết:

- `POST /api/moderation/check` (cần đăng nhập), body `{ "title": "...", "summary": "...", "bodyHtml": "..." }`
  (trường nào cũng có thể bỏ). Trả `{ hasProfanity, title, summary, bodyHtml }`: mỗi trường chỉ có
  giá trị (văn bản đã thay bằng `***`) khi bị đổi, còn lại là `null`. Dùng đúng bộ lọc lúc lưu bài nên
  kết quả khớp với những gì sẽ xảy ra khi đăng. Không lưu gì. Giới hạn: tiêu đề 300, tóm tắt 1.000,
  nội dung 100.000 ký tự (quá thì `400`); chưa đăng nhập thì `401`. Endpoint không gắn
  `[ProfanityFilter]` vì attribute đó sẽ làm sạch request trước và kết quả không bao giờ thấy thay đổi.
  Frontend không chứa danh sách từ cấm nào: nó chỉ hỏi endpoint này.
Bộ lọc chỉ áp dụng cho nội dung mới; nội dung đã đăng không bị đổi. Bản nháp tự lưu
cũng chưa lọc, nhưng khi xuất bản bản nháp đi qua API tạo/sửa bài nên vẫn bị lọc.
Danh sách thật có thể gộp thêm từ các nguồn mở (ví dụ kho `blue-eyes-vn/vietnamese-offensive-words`, giấy phép MIT,
ghi nguồn trong báo cáo); mục có số/ký hiệu, chỉ 1-2 chữ cái hoặc không dấu và rất ngắn nên được duyệt tay
(`banned-words.review.txt`, cũng không lên Git) vì dễ trùng chữ thường.
Các test dùng từ giả; một test đọc file danh sách thật khi nó có trên máy để kiểm tra từng
từ trong đó (và để câu tiếng Việt bình thường không bị chặn nhầm).

## Kiểm thử backend

Thông báo được tạo khi người khác trả lời chủ đề và khi câu trả lời được chấp
nhận. `SourceKey` có unique index theo người nhận để tránh tạo trùng; tác giả tự
trả lời chủ đề của mình không nhận thông báo.

```powershell
cd ..\backend.Tests
dotnet test
```
