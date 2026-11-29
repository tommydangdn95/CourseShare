namespace CourseShare.Service.Dtos.Accounts;

public sealed record RegisterAccountCommand(string FullName, string Email, string Password);
