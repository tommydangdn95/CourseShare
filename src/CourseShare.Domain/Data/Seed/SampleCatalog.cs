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
            CourseLevel.Beginner,
            "Xây dựng ứng dụng web đầu tiên với ASP.NET Core MVC: controller, view, model binding và Entity Framework Core.",
            "Khóa học đi từ lúc cài .NET SDK đến khi có một ứng dụng quản lý đơn giản chạy được.\nMỗi bài có video và phần ghi chú tóm tắt.",
            new[] { "Cài đặt môi trường và tạo project", "Controller, Action và Routing", "Razor View và Layout" }),
        new SampleCourse(
            "SQL Server cho lập trình viên",
            "Cơ sở dữ liệu",
            CourseLevel.Intermediate,
            "Thiết kế bảng, viết truy vấn JOIN, GROUP BY và đọc kế hoạch thực thi để tối ưu index.",
            "Dành cho người đã biết SELECT cơ bản và muốn viết truy vấn nhanh, đúng trên dữ liệu thật.",
            new[] { "Thiết kế bảng và kiểu dữ liệu", "Truy vấn JOIN và GROUP BY", "Index và kế hoạch thực thi" }),
        new SampleCourse(
            "Docker cho người mới bắt đầu",
            "DevOps",
            CourseLevel.Beginner,
            "Đóng gói ứng dụng bằng Docker: image, container, Dockerfile và Docker Compose.",
            "Sau khóa học bạn tự viết được Dockerfile và chạy ứng dụng web cùng SQL Server bằng Docker Compose.",
            new[] { "Image và container", "Viết Dockerfile", "Docker Compose cho ứng dụng nhiều dịch vụ" })
    };
}

public sealed record SampleCategory(string Name, string Description);

public sealed record SampleCourse(
    string Title,
    string CategoryName,
    CourseLevel Level,
    string ShortDescription,
    string Description,
    IReadOnlyList<string> LessonTitles);
