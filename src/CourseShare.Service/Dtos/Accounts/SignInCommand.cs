namespace CourseShare.Service.Dtos.Accounts;

public sealed record SignInCommand(string Email, string Password, bool RememberMe);
