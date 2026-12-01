namespace CourseShare.Services.ViewModels;

public static class ValidationMessages
{
    public const string PasswordPattern = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d).+$";
    public const string PasswordPatternMessage = "Mật khẩu phải có chữ hoa, chữ thường và chữ số.";
    public const string PasswordLengthMessage = "Mật khẩu phải có từ {2} đến {1} ký tự.";
    public const string MaximumLengthMessage = "{0} tối đa {1} ký tự.";
    public const string InvalidEmailMessage = "Email không hợp lệ.";
    public const int PasswordMinimumLength = 8;
    public const int PasswordMaximumLength = 100;
}
