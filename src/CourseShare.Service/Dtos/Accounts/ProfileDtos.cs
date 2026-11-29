using CourseShare.Service.Storage;

namespace CourseShare.Service.Dtos.Accounts;

public sealed record ProfileModel(string FullName, string Email, string? Bio, string? AvatarUrl, string Role);

public sealed record ProfileInput(string FullName, string? Bio, FileUpload? Avatar);

public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword);
