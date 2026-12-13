# TEST_CASES — AI Study Hub 2026

## Tài khoản seed
Mật khẩu demo: `StudyHub@2026`
- Admin: admin@aistudyhub.local
- Moderator: moderator@aistudyhub.local
- Mentor: mentor@aistudyhub.local
- Student: student@aistudyhub.local

## Auth & phân quyền
| ID | Request | Kỳ vọng |
|---|---|---|
| AUTH-01 | POST /api/auth/login với Student | 200, JWT 15 phút + refresh token 7 ngày |
| AUTH-02 | POST /api/auth/register | 201, tạo Student |
| AUTH-03 | POST /api/auth/refresh-token token hợp lệ | 200, token mới và token cũ bị revoke |
| AUTH-04 | Refresh lại token cũ | 401 |
| AUTH-05 | GET /api/auth/me không token | 401 |
| AUTH-06 | GET /api/admin/users bằng Student | 403 |
| AUTH-07 | GET /api/analytics/overview bằng Student | 403 |
| AUTH-08 | GET /api/admin/users bằng Admin | 200 |
| AUTH-09 | POST /api/courses/{id}/enroll bằng Student | 200; enroll trùng 409 |
| AUTH-10 | POST /api/courses bằng Student | 403 |
| AUTH-11 | PUT /api/moderation/users/{id}/active bằng Moderator | 200; tài khoản bị khóa không đăng nhập/refresh được |
| AUTH-12 | Moderator tự khóa tài khoản của mình | 400 |

## Course, lesson, progress, discussion và AI
| ID | Request | Kỳ vọng |
|---|---|---|
| API-01 | GET /api/courses?page=1&pageSize=5&level=Beginner | 200, tối đa 5 dòng |
| API-02 | GET /api/courses?keyword=API&sort=newest | 200, tìm kiếm và sắp xếp |
| API-03 | POST /api/courses bằng Mentor | 201 |
| API-03a | GET /api/courses/managed bằng Mentor | 200, chỉ trả khóa học do Mentor sở hữu |
| API-03b | POST /api/courses/{id}/publish bằng Mentor sở hữu | 200 |
| API-03c | POST publish khóa học của Mentor khác | 403 |
| API-03d | PUT course đặt isPublished=true khi thiếu quyền publish | 403 |
| API-04 | PUT /api/courses/{id} bởi Mentor sở hữu | 204 |
| API-05 | PUT course của Mentor khác | 403 |
| API-06 | GET /api/courses/{id}/lessons sau enroll | 200 |
| API-07 | POST lesson bởi Mentor sở hữu | 201 |
| API-08 | PUT /api/lessons/{id} bởi Moderator hoặc Mentor sở hữu | 204 |
| API-09 | PUT lesson bởi Student | 403 |
| API-10 | POST discussion khi chưa enroll | 403 |
| API-11 | GET /api/courses/{id}/progress khi chưa enroll | 403 |
| API-12 | GET /api/courses/{id}/progress sau enroll | 200, có danh sách bài và trạng thái |
| API-13 | PUT /api/lessons/{id}/progress với isCompleted=true | 200, tiến độ khóa học tăng theo số bài hoàn thành |
| API-14 | PUT lại progress với isCompleted=false | 200, tiến độ được tính lại giảm tương ứng |
| API-15 | Đánh dấu bài học thuộc khóa học chưa đăng ký | 403 |
| API-16 | GET discussion từ người không thuộc khóa học | 403 |
| API-17 | POST discussion nội dung rỗng hoặc trên 2.000 ký tự | 400 |
| API-18 | DELETE bài viết bởi tác giả | 204 |
| API-19 | DELETE bài viết người khác bởi Student | 403 |
| API-20 | DELETE bài viết bởi Moderator/Admin | 204 |
| AI-01 | POST /api/ai/assistant action=ask | 200 khi cấu hình AI key |
| AI-02 | action=summarize / quiz / explain | 200; quiz cần validate JSON trước khi chấm |

| UI-01 | Đăng ký bằng email mới và mật khẩu đúng policy | Tạo tài khoản Student, đăng nhập được |
| UI-02 | Đăng ký email đã tồn tại | Hiển thị lỗi, không tạo bản ghi trùng |
| UI-03 | Mentor mở Quản lý khóa học | Tạo khóa học, xem khóa của mình, thêm bài và xuất bản |
| UI-04 | Admin mở Quản trị | Xem số liệu, đổi role, khóa/mở người dùng |
| UI-05 | Student mở Trợ lý AI với API key hợp lệ | Hiển thị câu trả lời hoặc quiz có thể chấm điểm |

## Performance & security
- Gửi GET /api/courses?page=1&pageSize=50 lặp 100 lần, ghi p50/p95; pageSize phải được giới hạn 50.
- Kiểm tra truy vấn list course dùng AsNoTracking, Select projection, Count/Skip/Take phía SQL; không tải toàn bộ bảng.
- Bật EF Core command logging trong môi trường test, so sánh số query với 1 và 20 khóa học để tìm N+1.
- Kiểm tra unique index Enrollment(StudentId,CourseId), LessonProgress(StudentId,LessonId) và RefreshToken(TokenHash).
- Thử refresh token reuse, token hết hạn, user inactive, không token (401), thiếu quyền (403), Mentor sửa lesson không sở hữu.
- Kiểm tra role Admin/Moderator có thể xóa bài thảo luận; Student chỉ xóa bài của chính mình.
- Kiểm tra người dùng đã đăng nhập nhưng chưa đăng ký không thể đọc bài học, tiến độ hoặc thảo luận khóa học.

## Postman
Tạo environment biến `baseUrl` và `accessToken`. Login lấy `accessToken`; gửi header `Authorization: Bearer {{accessToken}}` cho endpoint protected. Các kết quả trong bảng là expected result; cần chạy thực tế trên SQL Server và ghi Actual Result, thời gian phản hồi, ảnh chụp trước khi nộp.


## Kiểm thử bổ sung giao diện và dữ liệu mẫu

| ID | Chức năng | Thao tác | Kết quả mong đợi |
|---|---|---|---|
| TC_AI_006 | AI ngoại tuyến | Không cấu hình Ai__ApiKey, nhập nội dung và chọn Tóm tắt | Trả về phần tóm tắt từ văn bản, không báo lỗi máy chủ |
| TC_AI_007 | Tạo quiz ngoại tuyến | Không cấu hình API key, nhập nội dung và chọn Tạo câu hỏi | Trả về tối đa 5 câu, mỗi câu có 4 lựa chọn và chấm điểm được |
| TC_AI_008 | Hỏi đáp ngoại tuyến | Không cấu hình API key, đặt câu hỏi khi không có ngữ cảnh | Hiển thị hướng dẫn cung cấp tài liệu, không giả vờ là AI trực tuyến |
| TC_MINE_004 | Khóa học của Mentor | Đăng nhập Mentor, mở Khóa học của tôi | Hiển thị các khóa học do Mentor tạo |
| TC_MINE_005 | Khóa học của Student | Đăng nhập Student đã đăng ký khóa học | Hiển thị khóa học, tiến độ và nút Vào học |
| TC_ADMIN_004 | Lọc người dùng | Đăng nhập Admin, nhập tên/email ở ô tìm kiếm | Chỉ hiển thị hàng khớp từ khóa |
| TC_ADMIN_005 | Phân trang người dùng | Mở trang quản trị khi có nhiều tài khoản | Hiển thị số lượng tài khoản và danh sách tối đa 100 tài khoản đầu |
| TC_COURSE_006 | Seed khóa học | Khởi động ứng dụng với database chưa có đủ danh mục | Bổ sung các khóa học còn thiếu, không tạo bản ghi trùng theo tên |
| TC_COURSE_007 | Index khóa học | Khởi động database mới trên SQL Server | Migration tạo index trên Category/Level thành công |


## Kiểm thử nâng cấp giao diện — nhánh upgrade/exam-readiness

| ID | Chức năng | Thao tác | Kết quả mong đợi |
|---|---|---|---|
| UI-06 | Phân trang thư viện | Mở thư viện, chuyển trang tiếp theo | Hiển thị tối đa 12 khóa học/trang; không lặp khóa học giữa các trang |
| UI-07 | Truy cập đủ dữ liệu | Đi đến trang cuối của thư viện | Có thể xem khóa học vượt quá 100 bản ghi nếu dữ liệu có hơn 100 khóa |
| UI-08 | Lọc danh mục | Nhập một danh mục có trong dữ liệu rồi nhấn Enter | Chỉ hiện khóa học thuộc danh mục tương ứng |
| UI-09 | Kết hợp bộ lọc | Chọn cấp độ, nhập từ khóa và tìm kiếm | API trả kết quả thỏa đồng thời các điều kiện |
| UI-10 | Số liệu dashboard | Mở Tổng quan | Tổng khóa học hiển thị bằng totalItems từ API |
| UI-11 | Chỉnh sửa khóa học | Mentor chỉnh sửa khóa học do mình sở hữu | API trả 204; thông tin mới hiển thị sau khi tải lại |
| UI-12 | Chặn sửa khóa học người khác | Mentor thử sửa khóa học không sở hữu | API trả 403 |
| UI-13 | Xóa khóa học | Chủ sở hữu hoặc Admin xóa khóa học | API trả 204; khóa học không còn trong danh sách quản lý |
| UI-14 | Không lộ thông tin đăng nhập demo | Mở hộp thoại đăng nhập trên trình duyệt mới | Email và mật khẩu để trống, không tự điền mật khẩu demo |
| UI-15 | Trợ lý AI khi nhà cung cấp lỗi | Có API key nhưng nhà cung cấp trả lỗi | Giao diện hiển thị thông báo lỗi, không hiển thị như câu trả lời AI thành công |

Các test case UI-06 đến UI-15 là kịch bản cần chạy thực tế; chưa được đánh dấu Passed cho đến khi có kết quả thực thi và ảnh chụp.
