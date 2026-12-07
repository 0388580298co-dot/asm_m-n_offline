# AI Study Hub 2026

Nền tảng học tập trực tuyến tích hợp AI, xây dựng bằng **ASP.NET Core 8 Web API**, **ASP.NET Core Identity**, **JWT + Refresh Token**, **Entity Framework Core** và **SQL Server**. Giao diện tiếng Việt được phục vụ trực tiếp từ `wwwroot`.

## Chức năng hiện có

- Đăng ký, đăng nhập, JWT access token và refresh token có lưu hash, thu hồi token.
- Vai trò Admin, Moderator, Mentor, Student; policy permission cho xuất bản khóa học, sửa bài học, xem thống kê và kiểm duyệt.
- Danh sách/tìm kiếm/lọc khóa học; Mentor tạo, sửa, xóa khóa học; đăng ký khóa học.
- Quản lý bài học theo khóa học; học viên xem bài học sau khi đăng ký.
- Theo dõi tiến độ từng bài: đánh dấu hoàn thành hoặc bỏ hoàn thành; tự tính phần trăm tiến độ khóa học.
- Thảo luận theo khóa học; giới hạn 2.000 ký tự; chủ bài viết, Moderator và Admin có thể xóa.
- Dashboard thống kê, quản trị người dùng, đổi vai trò và khóa/mở tài khoản.
- AI assistant: hỏi đáp, tóm tắt, tạo quiz và giải thích. Cần API key AI riêng.
- Giao diện responsive, trang khóa học, khóa học của tôi, học bài, thảo luận, AI và quản trị.
- Bộ test case và báo cáo sử dụng AI ở thư mục gốc.

## Yêu cầu

- Windows 10/11
- .NET SDK 8.0
- SQL Server LocalDB (đi kèm Visual Studio) hoặc SQL Server phù hợp.
- Kết nối Internet nếu sử dụng AI API hoặc tải font ngoài.

## Chạy dự án trên Visual Studio

1. Clone repository:
   ```bash
   git clone https://github.com/0388580298co-dot/asm_m-n_offline.git
   cd asm_m-n_offline
   ```
2. Mở `AIStudyHub.sln` bằng Visual Studio 2022.
3. Đặt `src/AIStudyHub.Api` làm Startup Project.
4. Kiểm tra connection string trong `src/AIStudyHub.Api/appsettings.json`. Mặc định dùng SQL Server LocalDB.
5. Chọn HTTPS profile và nhấn F5.

## Chạy bằng Terminal

Tại thư mục gốc repository:
```bash
dotnet restore
dotnet build AIStudyHub.sln
dotnet run --project src/AIStudyHub.Api
``

Mở URL hiển thị trong terminal. Swagger ở đường dẫn `/swagger` trong môi trường Development; giao diện web ở đường dẫn gốc `/`; kiểm tra trạng thái tại `/health`.

## Tài khoản demo

Mật khẩu chung: `StudyHub@2026`

| Vai trò | Email |
|---|---|
| Admin | admin@aistudyhub.local |
| Moderator | moderator@aistudyhub.local |
| Mentor | mentor@aistudyhub.local |
| Student | student@aistudyhub.local |

Tài khoản và khóa học mẫu được tạo tự động khi ứng dụng khởi động lần đầu.

## Cấu hình AI

Không commit API key lên Git. Có thể cấu hình biến môi trường trước khi chạy:

PowerShell:
```powershell
$env:Ai__ApiKey="YOUR_API_KEY"
dotnet run --project src/AIStudyHub.Api
``

Nếu chưa có API key, các chức năng AI sẽ trả thông báo chưa cấu hình; các chức năng học tập thông thường vẫn hoạt động.

## Cấu hình database và lưu ý

- Ứng dụng hiện gọi `EnsureCreatedAsync()` để tạo schema mới và seed dữ liệu trong môi trường bài tập/demo.
- **EnsureCreated không phải EF Core Migrations**. Nếu thay đổi schema sau khi database đã được tạo, cần xóa database demo để tạo lại hoặc bổ sung migration và chuyển sang `Database.MigrateAsync()` trước khi triển khai thật.
- Không dùng tài khoản demo, JWT key mẫu hoặc cấu hình mặc định cho môi trường production.
- Cần chạy kiểm thử tích hợp trên SQL Server thực tế trước khi nghiệm thu; GitHub Actions hiện kiểm tra biên dịch .NET, không thay thế kiểm thử database/API.

## API chính

| Nhóm | Endpoint |
|---|---|
| Auth | `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh-token`, `GET /api/auth/me` |
| Course | `GET /api/courses`, `GET /api/courses/{id}`, `POST /api/courses/{id}/enroll`, `GET /api/courses/mine` |
| Lesson | `GET /api/courses/{courseId}/lessons`, `POST /api/courses/{courseId}/lessons`, `PUT/DELETE /api/lessons/{id}` |
| Progress | `GET /api/courses/{courseId}/progress`, `PUT /api/lessons/{lessonId}/progress` |
| Discussion | `GET/POST /api/courses/{courseId}/discussion`, `DELETE /api/courses/{courseId}/discussion/{postId}` |
| Admin | `GET /api/admin/users`, `PUT /api/admin/users/{id}/active`, `PUT /api/admin/users/{id}/role` |
| AI | `POST /api/ai/assistant` |
| Health | `GET /health` |

## Kiểm thử

Xem `TEST_CASES.md`. Ghi kết quả thực tế, response body, thời gian phản hồi và ảnh chụp màn hình sau khi chạy trên môi trường của người kiểm thử.
