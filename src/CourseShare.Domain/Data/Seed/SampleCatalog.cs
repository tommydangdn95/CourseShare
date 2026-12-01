using CourseShare.Domain.Enums;

namespace CourseShare.Domain.Data.Seed;

public static class SampleCatalog
{
    public static readonly IReadOnlyList<SampleCategory> Categories = new[]
    {
        new SampleCategory("Lập trình Web", "ASP.NET Core, HTML, CSS, JavaScript và các framework front-end."),
        new SampleCategory("Lập trình Mobile", "Ứng dụng Android, iOS và đa nền tảng."),
        new SampleCategory("Cơ sở dữ liệu", "Thiết kế CSDL, SQL Server, tối ưu truy vấn."),
        new SampleCategory("DevOps", "Docker, CI/CD, triển khai và vận hành ứng dụng."),
        new SampleCategory("Kỹ năng mềm", "Làm việc nhóm, thuyết trình, quản lý thời gian.")
    };

    public static readonly IReadOnlyList<SampleCourse> Courses = new[]
    {
        new SampleCourse(
            "ASP.NET Core MVC từ cơ bản",
            "Lập trình Web",
            SeedAccounts.InstructorEmail,
            CourseLevel.Beginner,
            CourseStatus.Published,
            "Xây dựng ứng dụng web đầu tiên với ASP.NET Core MVC: controller, view, model binding và Entity Framework Core.",
            "Khóa học đi từ lúc cài .NET SDK đến khi có một ứng dụng quản lý đơn giản chạy được.\nMỗi bài có video và phần ghi chú tóm tắt.",
            new[]
            {
                new SampleLesson("Cài đặt môi trường và tạo project", "Cài .NET 8 SDK, tạo project bằng dotnet new mvc và chạy thử.\nCấu trúc thư mục Controllers, Views, wwwroot."),
                new SampleLesson("Controller, Action và Routing", "Conventional routing và attribute routing.\nTrả về View, Json, Redirect từ action."),
                new SampleLesson("Razor View và Layout", "Cú pháp Razor, layout, partial view và section.\nVì sao Razor tự encode dữ liệu khi hiển thị.")
            }),
        new SampleCourse(
            "SQL Server cho lập trình viên",
            "Cơ sở dữ liệu",
            SeedAccounts.InstructorEmail,
            CourseLevel.Intermediate,
            CourseStatus.Published,
            "Thiết kế bảng, viết truy vấn JOIN, GROUP BY và đọc kế hoạch thực thi để tối ưu index.",
            "Dành cho người đã biết SELECT cơ bản và muốn viết truy vấn nhanh, đúng trên dữ liệu thật.",
            new[]
            {
                new SampleLesson("Thiết kế bảng và kiểu dữ liệu", "Chọn kiểu dữ liệu phù hợp: nvarchar, datetime2, decimal.\nKhóa chính và index."),
                new SampleLesson("Truy vấn JOIN và GROUP BY", "INNER JOIN, LEFT JOIN và lỗi nhân bản dòng thường gặp.\nGROUP BY kết hợp HAVING."),
                new SampleLesson("Index và kế hoạch thực thi", "Đọc execution plan, nhận biết index scan và index seek.\nKhi nào cần filtered index.")
            }),
        new SampleCourse(
            "Docker cho người mới bắt đầu",
            "DevOps",
            SeedAccounts.InstructorEmail,
            CourseLevel.Beginner,
            CourseStatus.Published,
            "Đóng gói ứng dụng bằng Docker: image, container, Dockerfile và Docker Compose.",
            "Sau khóa học bạn tự viết được Dockerfile và chạy ứng dụng web cùng SQL Server bằng Docker Compose.",
            new[]
            {
                new SampleLesson("Image và container", "Khác nhau giữa image và container.\nCác lệnh docker run, ps, logs, stop."),
                new SampleLesson("Viết Dockerfile", "FROM, COPY, RUN, ENTRYPOINT.\nMulti-stage build cho ứng dụng .NET."),
                new SampleLesson("Docker Compose cho ứng dụng nhiều dịch vụ", "Khai báo web và database trong compose.yaml.\nVolume và biến môi trường.")
            }),
        new SampleCourse(
            "Entity Framework Core thực chiến",
            "Lập trình Web",
            SeedAccounts.InstructorEmail,
            CourseLevel.Advanced,
            CourseStatus.Draft,
            "Migration, truy vấn hiệu quả, xử lý đồng thời và xóa mềm với EF Core 8.",
            "Khóa học đang được soạn. Nội dung tập trung vào các vấn đề gặp trong dự án thật.",
            new[]
            {
                new SampleLesson("Migration và seed dữ liệu", "Tạo migration, đọc file sinh ra và seed dữ liệu theo môi trường."),
                new SampleLesson("Global query filter và xóa mềm", "Dùng query filter cho xóa mềm và cách bỏ qua bằng IgnoreQueryFilters.")
            }),
        new SampleCourse(
            "JavaScript hiện đại cho người mới",
            "Lập trình Web",
            SeedAccounts.SecondInstructorEmail,
            CourseLevel.Beginner,
            CourseStatus.Published,
            "Biến, hàm, mảng, object và async/await, đủ để viết tương tác cho trang web.",
            "Học JavaScript qua các ví dụ nhỏ chạy ngay trong trình duyệt, không cần cài đặt thêm công cụ.",
            new[]
            {
                new SampleLesson("Biến, kiểu dữ liệu và hàm", "let, const, arrow function.\nSo sánh == và ===."),
                new SampleLesson("Mảng và object", "map, filter, reduce.\nDestructuring và spread."),
                new SampleLesson("Promise và async/await", "Gọi API bằng fetch, xử lý lỗi bằng try/catch."),
                new SampleLesson("Thao tác DOM an toàn", "querySelector, textContent và lý do không dùng innerHTML với dữ liệu người dùng.")
            }),
        new SampleCourse(
            "Flutter cơ bản: ứng dụng di động đầu tiên",
            "Lập trình Mobile",
            SeedAccounts.SecondInstructorEmail,
            CourseLevel.Beginner,
            CourseStatus.Published,
            "Dựng giao diện bằng widget, quản lý trạng thái đơn giản và chạy ứng dụng trên Android.",
            "Khóa học hướng dẫn làm một ứng dụng ghi chú nhỏ từ đầu đến khi chạy trên điện thoại.",
            new[]
            {
                new SampleLesson("Cài Flutter và chạy ứng dụng mẫu", "Cài Flutter SDK, Android Studio và chạy ứng dụng counter."),
                new SampleLesson("Widget và bố cục", "Row, Column, Container, ListView.\nStateless và Stateful widget."),
                new SampleLesson("Điều hướng giữa các màn hình", "Navigator, truyền dữ liệu giữa hai màn hình.")
            }),
        new SampleCourse(
            "Thuyết trình kỹ thuật trước nhóm",
            "Kỹ năng mềm",
            SeedAccounts.SecondInstructorEmail,
            CourseLevel.Beginner,
            CourseStatus.Published,
            "Chuẩn bị nội dung, làm slide và trình bày một giải pháp kỹ thuật trong 10 phút.",
            "Dành cho sinh viên chuẩn bị bảo vệ đồ án và lập trình viên cần trình bày trong buổi họp nhóm.",
            new[]
            {
                new SampleLesson("Xác định thông điệp chính", "Một bài trình bày chỉ nên có một thông điệp chính.\nCấu trúc vấn đề, giải pháp, kết quả."),
                new SampleLesson("Slide gọn và dễ đọc", "Mỗi slide một ý, chữ đủ lớn, ưu tiên sơ đồ hơn đoạn văn."),
                new SampleLesson("Trả lời câu hỏi phản biện", "Chuẩn bị trước các câu hỏi khó và cách trả lời khi chưa chắc chắn.")
            }),
        new SampleCourse(
            "CI/CD với GitHub Actions",
            "DevOps",
            SeedAccounts.SecondInstructorEmail,
            CourseLevel.Intermediate,
            CourseStatus.Hidden,
            "Tự động build, test và triển khai ứng dụng .NET mỗi lần push code.",
            "Khóa học đang tạm ẩn để cập nhật nội dung theo phiên bản GitHub Actions mới.",
            new[]
            {
                new SampleLesson("Workflow đầu tiên", "Cấu trúc file workflow, trigger push và pull_request."),
                new SampleLesson("Build và test .NET", "Cache NuGet, chạy dotnet test và xuất kết quả."),
                new SampleLesson("Triển khai tự động", "Dùng secret và environment để triển khai lên server.")
            })
    };

    public static readonly IReadOnlyList<SampleEnrollment> Enrollments = new[]
    {
        new SampleEnrollment(SeedAccounts.StudentEmail, "ASP.NET Core MVC từ cơ bản", CompletedLessonCount: 2),
        new SampleEnrollment(SeedAccounts.StudentEmail, "Docker cho người mới bắt đầu", CompletedLessonCount: 3),
        new SampleEnrollment(SeedAccounts.StudentEmail, "JavaScript hiện đại cho người mới", CompletedLessonCount: 0),
        new SampleEnrollment(SeedAccounts.SecondStudentEmail, "ASP.NET Core MVC từ cơ bản", CompletedLessonCount: 1),
        new SampleEnrollment(SeedAccounts.SecondStudentEmail, "SQL Server cho lập trình viên", CompletedLessonCount: 3),
        new SampleEnrollment(SeedAccounts.SecondStudentEmail, "JavaScript hiện đại cho người mới", CompletedLessonCount: 2),
        new SampleEnrollment(SeedAccounts.SecondStudentEmail, "Flutter cơ bản: ứng dụng di động đầu tiên", CompletedLessonCount: 1),
        new SampleEnrollment(SeedAccounts.SecondStudentEmail, "CI/CD với GitHub Actions", CompletedLessonCount: 1),
        new SampleEnrollment(SeedAccounts.LockedStudentEmail, "ASP.NET Core MVC từ cơ bản", CompletedLessonCount: 0)
    };
}

public sealed record SampleCategory(string Name, string Description);

public sealed record SampleLesson(string Title, string Content);

public sealed record SampleCourse(
    string Title,
    string CategoryName,
    string InstructorEmail,
    CourseLevel Level,
    CourseStatus Status,
    string ShortDescription,
    string Description,
    IReadOnlyList<SampleLesson> Lessons);

public sealed record SampleEnrollment(string StudentEmail, string CourseTitle, int CompletedLessonCount);
