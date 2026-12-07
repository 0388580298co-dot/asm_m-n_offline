# AI_USAGE_REPORT — AI Study Hub 2026

## Công cụ
ChatGPT hỗ trợ phân tích assignment, scaffold kiến trúc, review API/security và tạo test cases. AI Assistant có thể gọi API OpenAI tương thích Chat Completions; API key cấu hình qua biến môi trường Ai__ApiKey, không commit key.

## Prompt quan trọng
1. Thiết kế ASP.NET Core 8 Web API phân lớp, Identity, EF Core, SQL Server.
2. Review JWT access token 15 phút, refresh token 7 ngày, lưu hash, rotation và revoke.
3. Thiết kế authorization theo Role, permission claims và ownership của Mentor với Lesson.
4. Tối ưu EF Core bằng AsNoTracking, DTO projection, filter và pagination, phát hiện N+1.
5. Sinh Postman test cases cho 401/403, CRUD, enrollment, AI và performance.

## Phần code có AI hỗ trợ
Entities, DbContext, seed roles/users/courses/lessons, TokenService, controllers, AI service, frontend JavaScript, TEST_CASES.md.

## Security/performance issues cần xác minh
- Refresh token chỉ lưu SHA-256 hash; rotation revoke token cũ.
- Course list projection DTO, AsNoTracking và pagination server-side.
- Enrollment có unique index chống đăng ký trùng.
- Role/permission claims giới hạn admin API và analytics.
- Lesson editing phải xác minh Mentor sở hữu course; Moderator có quyền kiểm duyệt.
- Giới hạn page size, prompt/context length và token output.

## Refactor và xác minh thủ công
Build và chạy trên SQL Server thật; thử IDOR bằng cách thay courseId/lessonId; kiểm tra token reuse, expiry, user inactive; đo p50/p95; validate response quiz schema; thay signing key và mật khẩu demo trước deploy. Các test cases là expected result, chưa được coi là bằng chứng đã thực thi.

## Hạn chế
AI có thể sinh code không tương thích package hoặc bỏ sót business rules; cần build và kiểm thử. Nội dung/đáp án quiz do mô hình sinh cần review. Khi không có Ai__ApiKey, endpoint trả thông báo cấu hình, không phải AI offline thực sự.
