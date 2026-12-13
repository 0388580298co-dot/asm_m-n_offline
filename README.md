# AI Study Hub 2026

Nền tảng học tập trực tuyến tích hợp AI, xây dựng bằng **ASP.NET Core 8 Web API**, **ASP.NET Core Identity**, **JWT + Refresh Token**, **Entity Framework Core** và **SQL Server**. Giao diện tiếng Việt được phục vụ trực tiếp từ `wwwroot`.

## Chức năng hiện có

- Đăng ký, đăng nhập, JWT access token và refresh token có lưu hash, thu hồi token.
- Vai trò Admin, Moderator, Mentor, Student; policy permission cho xuất bản khóa học, sửa bài học, xem thống kê và kiểm duyệt.
- Danh sách/tìm kiếm/lọc khóa học; Mentor tạo, sửa, xóa khóa học; đăng ký khóa học.
- Quản lý bài học theo khóa học; học viên xem bài học sau khi đăng ký.
- Theo dõi tiến độ từng bài: đánh dấu hoàn thành hoặc bỏ hoàn thành; tự tính phần trăm tiến độ khóa học.
- Thảo luận theo khóa học; giới hạn 2.000 ký tự; chủ bài viết, Moderator và Admin có thể xóa.
- Dashboard thống kê, quản trị người dùng, lọc tài khoản theo tên/email, đổi vai trò và khóa/mở tài khoản.
- AI assistant: hỏi đáp, tóm tắt, tạo quiz và giải thích; có chế độ ngoại tuyến dựa trên nội dung người học nhập. Muốn hỏi đáp bằng mô hình AI trực tuyến cần API key riêng.
- Giao diện responsive có đăng ký/đăng nhập, trang khóa học, khóa học của tôi, quản lý khóa học dành cho Mentor, học bài, thảo luận, làm quiz AI và quản trị người dùng.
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
5. Nếu database đã được tạo bởi phiên bản cũ, sao lưu trước và đọc mục Cấu hình database và lưu ý. Nếu cần chạy smoke test qua HTTPS lần đầu, chạy `dotnet dev-certs https --trust`. Chọn HTTPS profile và nhấn F5.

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

Tài khoản demo và 28 khóa học mẫu (mỗi khóa có 3 bài học) được bổ sung tự động khi ứng dụng khởi động; khóa học đã tồn tại không bị tạo trùng.

## Cấu hình AI (Google Gemini)

Dự án đã được đặt mặc định để gọi Google Gemini qua giao diện API tương thích OpenAI:

- Base URL: `https://generativelanguage.googleapis.com/v1beta/openai/`
- Model mặc định: `gemini-3.5-flash-lite`
- API key: **không lưu trong Git**. Tạo key tại [Google AI Studio](https://aistudio.google.com/apikey).

Sau khi tạo API key, cách đơn giản và an toàn hơn là chạy script có sẵn:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/run-with-gemini.ps1
```

Script sẽ hỏi API key theo dạng nhập ẩn (không hiện ký tự), chỉ giữ key trong biến môi trường của tiến trình đang chạy và tự xóa biến khi ứng dụng dừng. Không cần ghi key vào file cấu hình.

Cách chạy thủ công nếu muốn:

```powershell
$env:Ai__ApiKey="DAN_API_KEY_GEMINI_CUA_BAN_VAO_DAY"
dotnet run --project src/AIStudyHub.Api
```

Nếu ứng dụng đang chạy trong Visual Studio, hãy đóng phiên chạy hiện tại, mở **View > Terminal** tại thư mục dự án, đặt biến môi trường trong terminal rồi chạy lệnh trên. Biến môi trường chỉ áp dụng cho tiến trình được khởi chạy từ terminal đó.

Không dán API key vào mã JavaScript, không commit key lên GitHub và không gửi key trong ảnh chụp màn hình. Nếu key từng bị công khai, hãy thu hồi và tạo key mới.

Khi chưa có key, AI vẫn dùng chế độ ngoại tuyến hiện có. Hạn mức miễn phí Gemini phụ thuộc tài khoản, model, khu vực và chính sách hiện hành; không đảm bảo mọi tài khoản đều được cấp free tier. Nếu gặp lỗi 403/429, kiểm tra trạng thái dự án, model và hạn mức trong Google AI Studio.

## Cấu hình database và lưu ý

- Ứng dụng áp dụng migration SQL Server `202612070001_InitialCreate` bằng `Database.MigrateAsync()` khi khởi động, sau đó seed roles, tài khoản demo và khóa học mẫu.
- Nếu bạn đã chạy phiên bản cũ dùng `EnsureCreated`, migration baseline sẽ bỏ qua các bảng đã tồn tại và tạo những bảng còn thiếu. Hãy sao lưu database trước khi chạy; nếu schema cũ đã bị chỉnh sửa khác với model hiện tại, nên tạo database demo mới để tránh xung đột.
- Migration baseline hiện có thể khởi tạo database mới. Migration baseline đã có cho database mới. Khi phát triển các phiên bản tiếp theo, cần tạo và commit EF Core Model Snapshot tương ứng trước khi scaffold migration tiếp theo; kiểm thử nâng cấp từ schema cũ trước khi triển khai thật.
- Có thể ghi đè secret bằng biến môi trường: `Jwt__Key` (chuỗi ngẫu nhiên dài tối thiểu 32 ký tự), `Ai__ApiKey`, `ConnectionStrings__DefaultConnection`. Không dùng tài khoản demo, JWT key mẫu hoặc cấu hình mặc định cho môi trường production.
- Cần chạy kiểm thử tích hợp trên SQL Server thực tế trước khi nghiệm thu; GitHub Actions hiện kiểm tra biên dịch .NET, không thay thế kiểm thử database/API.

## API chính

| Nhóm | Endpoint |
|---|---|
| Auth | `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/refresh-token`, `GET /api/auth/me` |
| Course | `GET /api/courses`, `GET /api/courses/{id}`, `GET /api/courses/managed`, `POST /api/courses`, `POST /api/courses/{id}/publish`, `POST /api/courses/{id}/enroll`, `GET /api/courses/mine` |
| Lesson | `GET /api/courses/{courseId}/lessons`, `POST /api/courses/{courseId}/lessons`, `PUT/DELETE /api/lessons/{id}` |
| Progress | `GET /api/courses/{courseId}/progress`, `PUT /api/lessons/{lessonId}/progress` |
| Discussion | `GET/POST /api/courses/{courseId}/discussion`, `DELETE /api/courses/{courseId}/discussion/{postId}` |
| Admin / Moderation | `GET /api/admin/users`, `PUT /api/admin/users/{id}/active`, `PUT /api/admin/users/{id}/role`, `PUT /api/moderation/users/{id}/active` |
| AI | `POST /api/ai/assistant` |
| Health | `GET /health` |

## Kiểm thử

Xem `TEST_CASES.md`. Có thể chạy smoke test trên Windows sau khi khởi động ứng dụng: `powershell -ExecutionPolicy Bypass -File scripts/smoke-test.ps1 -BaseUrl https://localhost:7043`. Nếu URL thực tế khác, truyền URL đang hiển thị trong terminal. Ghi kết quả thực tế, response body, thời gian phản hồi và ảnh chụp màn hình sau khi chạy trên môi trường của người kiểm thử.


## Giao diện và thư viện khóa học

- Giao diện đã được làm mới theo phong cách nền tảng EdTech hiện đại, có sidebar điều hướng, dashboard, thẻ thống kê, chế độ sáng/tối và bố cục responsive.
- Thư viện dữ liệu seed hiện có **108 khóa học** thuộc nhiều nhóm: lập trình, thiết kế, dữ liệu, AI, cloud, mạng máy tính, an toàn thông tin và kiểm thử.
- Ảnh bìa khóa học sử dụng ảnh Unsplash chất lượng cao; hệ thống có ảnh dự phòng khi ảnh chính không tải được.
- Các khóa học mới được thêm tự động khi chạy ứng dụng và hoàn tất bước khởi tạo cơ sở dữ liệu.


## Cập nhật giao diện và khả năng sử dụng (nhánh upgrade/exam-readiness)

- Thư viện khóa học hiển thị 12 khóa học mỗi trang, có nút trang trước/trang sau và tổng số kết quả. Người học có thể truy cập đầy đủ các khóa học thay vì chỉ xem 100 dòng đầu.
- Bổ sung lọc theo danh mục, cấp độ và từ khóa; nhấn Enter để tìm nhanh.
- Số lượng khóa học trên dashboard được lấy từ API, không còn là số liệu viết cứng trong giao diện.
- Mentor/Admin có thể mở màn hình chỉnh sửa thông tin khóa học và xóa khóa học ngay tại khu vực quản lý.
- Form đăng nhập không điền sẵn email/mật khẩu demo. Tài khoản mẫu vẫn được ghi ở phần Tài khoản demo để dùng khi trình diễn.
- Bổ sung trạng thái focus bàn phím, bố cục phân trang trên màn hình nhỏ và giới hạn chiều cao nội dung thẻ khóa học.
- Trợ lý AI mô tả đúng giới hạn: không có API key thì dùng xử lý văn bản ngoại tuyến; nếu nhà cung cấp AI lỗi thì hiển thị lỗi, không tự nhận đã chuyển sang AI ngoại tuyến.

**Lưu ý:** Các thay đổi trên đã được ghi vào nhánh riêng. Cần chạy `dotnet build AIStudyHub.sln`, khởi động ứng dụng và thực hiện các test case mới trên SQL Server/LocalDB trước khi gộp vào `main` hoặc đem đi thi.


## Cập nhật giao diện và khả năng sử dụng (nhánh upgrade/exam-readiness)

- Thư viện khóa học hiển thị 12 khóa học mỗi trang, có nút trang trước/trang sau và tổng số kết quả. Người học có thể truy cập đầy đủ các khóa học thay vì chỉ xem 100 dòng đầu.
- Bổ sung lọc theo danh mục, cấp độ và từ khóa; nhấn Enter để tìm nhanh.
- Số lượng khóa học trên dashboard được lấy từ API, không còn là số liệu viết cứng trong giao diện.
- Mentor/Admin có thể mở màn hình chỉnh sửa thông tin khóa học và xóa khóa học ngay tại khu vực quản lý.
- Form đăng nhập không điền sẵn email/mật khẩu demo. Tài khoản mẫu vẫn được ghi ở phần Tài khoản demo để dùng khi trình diễn.
- Bổ sung trạng thái focus bàn phím, bố cục phân trang trên màn hình nhỏ và giới hạn chiều cao nội dung thẻ khóa học.
- Trợ lý AI mô tả đúng giới hạn: không có API key thì dùng xử lý văn bản ngoại tuyến; nếu nhà cung cấp AI lỗi thì hiển thị lỗi, không tự nhận đã chuyển sang AI ngoại tuyến.

**Lưu ý:** Các thay đổi trên đã được ghi vào nhánh riêng. Cần chạy `dotnet build AIStudyHub.sln`, khởi động ứng dụng và thực hiện các test case mới trên SQL Server/LocalDB trước khi gộp vào `main` hoặc đem đi thi.
