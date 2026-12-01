using CourseShare.Services.Consts;

namespace CourseShare.Services.Data;

public static class SeedAccounts
{
    public const string AdminEmail = "admin@courseshare.local";
    public const string InstructorEmail = "instructor@courseshare.local";
    public const string SecondInstructorEmail = "instructor2@courseshare.local";
    public const string StudentEmail = "student@courseshare.local";
    public const string SecondStudentEmail = "student2@courseshare.local";
    public const string LockedStudentEmail = "locked@courseshare.local";

    public static readonly IReadOnlyList<SeedAccount> All = new[]
    {
        new SeedAccount(AdminEmail, "Quản trị viên", RoleConst.Admin),
        new SeedAccount(InstructorEmail, "Nguyễn Minh Khoa", RoleConst.Instructor,
            "Kỹ sư phần mềm 8 năm kinh nghiệm với .NET, SQL Server và Docker. Hiện dạy lập trình web cho sinh viên năm 3."),
        new SeedAccount(SecondInstructorEmail, "Lê Thảo Vy", RoleConst.Instructor,
            "Lập trình viên front-end và mobile. Thích giải thích khái niệm khó bằng ví dụ nhỏ chạy được ngay."),
        new SeedAccount(StudentEmail, "Trần Thu Hà", RoleConst.Student),
        new SeedAccount(SecondStudentEmail, "Phạm Gia Bảo", RoleConst.Student),
        new SeedAccount(LockedStudentEmail, "Võ Ngọc Ánh", RoleConst.Student, IsLocked: true)
    };
}

public sealed record SeedAccount(string Email, string FullName, string Role, string? Biography = null, bool IsLocked = false);
