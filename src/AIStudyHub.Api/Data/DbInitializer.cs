using AIStudyHub.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AIStudyHub.Api.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider root)
    {
        using var scope = root.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Admin", "Moderator", "Mentor", "Student" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var demoUsers = new[]
        {
            ("admin@aistudyhub.local", "Admin Demo", "Admin"),
            ("moderator@aistudyhub.local", "Moderator Demo", "Moderator"),
            ("mentor@aistudyhub.local", "Mentor Demo", "Mentor"),
            ("student@aistudyhub.local", "Student Demo", "Student")
        };

        foreach (var item in demoUsers)
        {
            var user = await users.FindByEmailAsync(item.Item1);
            if (user == null)
            {
                user = new ApplicationUser { UserName = item.Item1, Email = item.Item1, EmailConfirmed = true, FullName = item.Item2 };
                var result = await users.CreateAsync(user, "StudyHub@2026");
                if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
                await users.AddToRoleAsync(user, item.Item3);
            }

            var permissions = item.Item3 switch
            {
                "Admin" => new[] { "Course.Publish", "Analytics.View", "Student.Ban", "Lesson.Edit" },
                "Mentor" => new[] { "Course.Publish", "Lesson.Edit" },
                "Moderator" => new[] { "Lesson.Edit", "Student.Ban" },
                _ => Array.Empty<string>()
            };
            var claims = await users.GetClaimsAsync(user);
            foreach (var permission in permissions)
                if (!claims.Any(c => c.Type == "permission" && c.Value == permission))
                    await users.AddClaimAsync(user, new System.Security.Claims.Claim("permission", permission));
        }

        var mentor = await users.FindByEmailAsync("mentor@aistudyhub.local")
            ?? throw new InvalidOperationException("Không tìm thấy tài khoản mentor demo.");

        var catalog = new (string Title, string Description, string Category, string Level, string Image)[]
        {
            ("Lập trình C# từ cơ bản", "Học C# và lập trình hướng đối tượng qua ví dụ thực tế.", "Lập trình", "Beginner", "photo-1515879218367-8466d910aaa4"),
            ("HTML và CSS cho người mới", "Tạo trang web đầu tiên với HTML semantic và CSS responsive.", "Thiết kế web", "Beginner", "photo-1498050108023-c5249f4df085"),
            ("JavaScript thực hành", "Nắm vững JavaScript hiện đại, DOM, sự kiện và lưu trữ dữ liệu.", "Lập trình", "Intermediate", "photo-1555066072-9e4e2b8f3f7b"),
            ("SQL Server căn bản", "Thiết kế cơ sở dữ liệu quan hệ và truy vấn SQL Server hiệu quả.", "Cơ sở dữ liệu", "Beginner", "photo-1544383835-bda2bc66a55d"),
            ("ASP.NET Core MVC .NET 8", "Xây dựng website quản lý theo mô hình MVC với Entity Framework Core.", "Lập trình", "Intermediate", "photo-1516321318423-f06f85e504b3"),
            ("Python cho người mới", "Làm quen cú pháp Python, cấu trúc dữ liệu và bài tập thực hành.", "Lập trình", "Beginner", "photo-1526379095098-d400fd0bf935"),
            ("Java căn bản và OOP", "Học Java, class, object, kế thừa, interface và xử lý ngoại lệ.", "Lập trình", "Beginner", "photo-1515879218367-8466d910aaa4"),
            ("Git và GitHub thực chiến", "Quản lý phiên bản, branch, commit, pull request và làm việc nhóm.", "Công cụ", "Beginner", "photo-1556075798-4825dfaaf498"),
            ("React từ cơ bản đến dự án", "Xây dựng giao diện React với component, hooks, router và API.", "Thiết kế web", "Intermediate", "photo-1633356122544-f134324a6cee"),
            ("Node.js và REST API", "Tạo backend JavaScript, xác thực và xây dựng REST API.", "Lập trình", "Intermediate", "photo-1627398242454-45a1465c2479"),
            ("Thiết kế UI/UX căn bản", "Nghiên cứu người dùng, wireframe, prototype và thiết kế trải nghiệm.", "Thiết kế", "Beginner", "photo-1561070791-2526d30994b5"),
            ("Figma thực hành", "Thiết kế giao diện website và ứng dụng bằng Figma.", "Thiết kế", "Beginner", "photo-1586717791821-3f44a563fa4c"),
            ("Kiểm thử phần mềm cơ bản", "Học test case, black-box testing, regression và báo cáo lỗi.", "Kiểm thử", "Beginner", "photo-1516321318423-f06f85e504b3"),
            ("Kiểm thử API với Postman", "Kiểm thử endpoint, biến môi trường, collection và tự động hóa.", "Kiểm thử", "Intermediate", "photo-1558494949-ef010cbdcc31"),
            ("Phân tích dữ liệu với Excel", "Làm sạch dữ liệu, hàm thông dụng, PivotTable và biểu đồ.", "Dữ liệu", "Beginner", "photo-1460925895917-afdab827c52f"),
            ("Power BI trực quan dữ liệu", "Tạo mô hình dữ liệu, DAX cơ bản và dashboard báo cáo.", "Dữ liệu", "Intermediate", "photo-1551288049-bebda4e38f71"),
            ("Python phân tích dữ liệu", "Sử dụng pandas, NumPy và Matplotlib để phân tích dữ liệu.", "Dữ liệu", "Intermediate", "photo-1551288049-bebda4e38f71"),
            ("Machine Learning nhập môn", "Hiểu quy trình học máy, dữ liệu huấn luyện và mô hình dự đoán.", "Trí tuệ nhân tạo", "Intermediate", "photo-1677442136019-21780ecad995"),
            ("Ứng dụng AI trong học tập", "Sử dụng AI có trách nhiệm để nghiên cứu, ghi chú và tự học.", "Trí tuệ nhân tạo", "Beginner", "photo-1677442136019-21780ecad995"),
            ("An toàn thông tin căn bản", "Nhận biết rủi ro, mật khẩu an toàn, phishing và bảo vệ dữ liệu.", "An toàn thông tin", "Beginner", "photo-1550751827-4bd374c3f58b"),
            ("Mạng máy tính căn bản", "Tìm hiểu TCP/IP, DNS, HTTP, địa chỉ IP và mô hình mạng.", "Mạng máy tính", "Beginner", "photo-1451187580459-43490279c0fa"),
            ("Linux cho lập trình viên", "Sử dụng terminal, quản lý file, quyền truy cập và shell cơ bản.", "Công cụ", "Intermediate", "photo-1629654297299-c8506221ca97"),
            ("Lập trình Android nhập môn", "Tìm hiểu ứng dụng Android, giao diện, vòng đời và lưu trữ.", "Lập trình", "Beginner", "photo-1607252650355-f7fd0460ccdb"),
            ("Kỹ năng thuyết trình", "Xây dựng nội dung, thiết kế slide và trình bày tự tin.", "Kỹ năng mềm", "Beginner", "photo-1475721027785-f74eccf877e2"),
            ("Quản lý dự án Agile và Scrum", "Lập kế hoạch sprint, backlog, daily meeting và retrospective.", "Quản lý dự án", "Intermediate", "photo-1454165804606-c3d57bc86b40"),
            ("Cấu trúc dữ liệu và giải thuật", "Rèn tư duy thuật toán với mảng, danh sách, tìm kiếm và sắp xếp.", "Lập trình", "Advanced", "photo-1515879218367-8466d910aaa4"),
            ("Lập trình hướng đối tượng", "Thiết kế phần mềm bằng class, interface, kế thừa và đa hình.", "Lập trình", "Intermediate", "photo-1516321318423-f06f85e504b3"),
            ("Xây dựng portfolio cá nhân", "Tạo website giới thiệu bản thân và dự án để ứng tuyển thực tập.", "Phát triển nghề nghiệp", "Beginner", "photo-1498050108023-c5249f4df085")
        };

        foreach (var item in catalog)
        {
            if (await db.Courses.AnyAsync(c => c.Title == item.Title)) continue;
            var course = new Course
            {
                Title = item.Title,
                Description = item.Description,
                Category = item.Category,
                Level = item.Level,
                Price = 0,
                IsPublished = true,
                MentorId = mentor.Id,
                Thumbnail = "https://images.unsplash.com/" + item.Image + "?auto=format&fit=crop&w=900&q=80"
            };
            var lessons = new[]
            {
                ("Tổng quan và kiến thức nền tảng", "Giới thiệu mục tiêu khóa học, thuật ngữ quan trọng, môi trường thực hành và kiến thức nền cần chuẩn bị."),
                ("Thực hành theo từng bước", "Thực hành nội dung trọng tâm qua ví dụ cụ thể. Người học cần tự viết lại, chạy thử, quan sát kết quả và ghi chú lỗi gặp phải."),
                ("Bài tập ứng dụng và tổng kết", "Hoàn thành bài tập nhỏ, tự đánh giá kết quả, ôn tập kiến thức và xác định nội dung cần học tiếp.")
            };
            for (var i = 0; i < lessons.Length; i++)
                course.Lessons.Add(new Lesson { Title = lessons[i].Item1, Content = item.Title + ": " + lessons[i].Item2, Order = i + 1, DurationMinutes = 25 });
            db.Courses.Add(course);
        }
        await db.SaveChangesAsync();
    }
}
