# TechForum

**Diễn đàn công nghệ cho người Việt**: nơi chia sẻ bài viết, hỏi đáp và thảo luận về lập trình.

Trang web: **https://www.techforum.id.vn** · Giao diện tiếng Việt và tiếng Anh, sáng và tối, dùng tốt trên điện thoại.

> Trang chạy trên các gói miễn phí, nên lần mở đầu tiên sau một lúc vắng khách có thể mất khoảng một phút.

![Trang đọc bài và hộp thư thông báo](docs/images/notifications.png)

## Làm được gì

**Khách**

- Đọc bài viết, câu hỏi và thảo luận; lọc theo chuyên mục, thẻ, mới nhất, nổi bật tuần.
- Tìm kiếm, xem bảng xếp hạng bài viết và tác giả, xem hồ sơ thành viên.

**Thành viên**

- Đăng ký bằng email hoặc Google, xác minh email, đặt lại mật khẩu.
- Viết bài bằng trình soạn thảo có ảnh, video và code; bản nháp tự lưu.
- Đặt câu hỏi, có gợi ý những câu tương tự đã được hỏi.
- Trả lời, phản hồi, nhắc tên người khác bằng `@`, chọn câu trả lời đúng cho câu hỏi của mình.
- Hỏi trợ lý AI ngay trong bài: tóm tắt, giải thích dễ hiểu hơn, giải thích từng khối code.
- Bình chọn, lưu bài, theo dõi tác giả, tích điểm danh tiếng.
- Nhận thông báo ngay khi có người trả lời, bình chọn hoặc theo dõi, không cần tải lại trang.
- Xem số liệu bài của mình ở Trung tâm sáng tác.

**Quản trị viên**

- Xem số liệu và biểu đồ hoạt động của diễn đàn.
- Duyệt nội dung, ảnh, video và báo cáo vi phạm; lọc từ ngữ không phù hợp.
- Cấm đăng bài hoặc khóa tài khoản có thời hạn; mọi thao tác đều có nhật ký.
- Quản lý chuyên mục, thẻ, banner và tài khoản.

<img alt="Đọc bài trên điện thoại" src="docs/images/mobile.png" width="260">

## Công nghệ

| Phần | Dùng |
|---|---|
| Giao diện | React 19, TypeScript, Vite, MUI, TanStack Query, Zustand, TipTap, i18next, Motion |
| API | ASP.NET Core 9, Entity Framework Core, ASP.NET Core Identity, JWT, SignalR |
| Dữ liệu | SQL Server (Azure SQL khi chạy thật), Cloudinary cho ảnh và video |
| Kiểm thử | xUnit cho API, Vitest cho giao diện, chạy tự động bằng GitHub Actions |
| Triển khai | Docker Compose trên máy; Vercel, Render và Azure SQL khi chạy thật |

```
Trình duyệt ──► Giao diện React ──► API ASP.NET Core ──► SQL Server
     ▲                                   │    │
     └────── SignalR (thông báo) ────────┘    └──► Cloudinary (ảnh, video)
```

API chia ba tầng: Controller nhận yêu cầu, Service xử lý nghiệp vụ, Repository đọc và ghi dữ liệu. Giao diện chia theo
chức năng, mỗi chức năng nằm gọn trong một thư mục.

## Chạy thử trên máy

Chỉ cần [Docker Desktop](https://www.docker.com/products/docker-desktop/).

1. Tải mã nguồn:

   ```powershell
   git clone https://github.com/ThangTech/TechForum.git
   cd TechForum
   ```

2. Chép tệp cấu hình, rồi mở `.env` và điền hai dòng bắt buộc `DB_PASSWORD` và `JWT_SIGNING_KEY` (trong tệp có hướng dẫn):

   ```powershell
   Copy-Item .env.example .env
   ```

3. Chạy:

   ```powershell
   docker compose up -d --build
   ```

4. Mở http://localhost:8088. Database được tạo tự động, có sẵn chuyên mục, thẻ và vài bài mẫu.

Email xác minh trên máy không gửi ra ngoài mà hiện ở http://localhost:8025. Muốn tải ảnh, video hoặc đăng nhập bằng Google
thì điền thêm khóa của Cloudinary và Google vào `.env`; để trống thì các phần còn lại vẫn chạy.

## Thư mục

| Thư mục | Nội dung |
|---|---|
| [`frontend/`](frontend/README.md) | Giao diện web |
| [`backend/`](backend/README.md) | API |
| `backend.Tests/` | Kiểm thử của API |
| [`docs/DEPLOY.md`](docs/DEPLOY.md) | Cách đưa lên môi trường thật |
| [`DESIGN.md`](DESIGN.md) | Quy tắc giao diện |
| [`RULE.md`](RULE.md) | Quy tắc viết code |

## Chạy kiểm thử

```powershell
dotnet test backend.Tests
```

```powershell
cd frontend
npm ci
npm test
```
