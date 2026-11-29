using CourseShare.Domain.Common;

namespace CourseShare.Domain.Data.Seed;

public static class SeedAccounts
{
    public const string AdminEmail = "admin@courseshare.local";
    public const string InstructorEmail = "instructor@courseshare.local";
    public const string StudentEmail = "student@courseshare.local";

    public static readonly IReadOnlyList<SeedAccount> All = new[]
    {
        new SeedAccount(AdminEmail, "Quản trị viên", Roles.Admin, Biography: null),
        new SeedAccount(InstructorEmail, "Nguyễn Minh Khoa", Roles.Instructor,
            "Kỹ sư phần mềm 8 năm kinh nghiệm với .NET, SQL Server và Docker. Hiện dạy lập trình web cho sinh viên năm 3."),
        new SeedAccount(StudentEmail, "Trần Thu Hà", Roles.Student, Biography: null)
    };
}

public sealed record SeedAccount(string Email, string FullName, string Role, string? Biography);
