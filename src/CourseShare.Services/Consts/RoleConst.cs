using CourseShare.Services.Enums;

namespace CourseShare.Services.Consts;

public static class RoleConst
{
    public const string Admin = nameof(RoleType.Admin);
    public const string Instructor = nameof(RoleType.Instructor);
    public const string Student = nameof(RoleType.Student);

    public const string InstructorOrAdmin = Instructor + "," + Admin;

    public static readonly IReadOnlyList<string> All = new[] { Admin, Instructor, Student };
    public static readonly IReadOnlyList<string> Assignable = new[] { Student, Instructor };
    public static readonly IReadOnlyList<string> CourseOwners = new[] { Instructor, Admin };
}
