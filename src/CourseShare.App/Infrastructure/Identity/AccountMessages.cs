namespace CourseShare.App.Infrastructure.Identity;

public static class AccountMessages
{
    public const string RegistrationSucceeded = "Đăng ký thành công. Chào mừng bạn đến với CourseShare.";
    public const string InvalidCredentials = "Email hoặc mật khẩu không đúng.";
    public const string AccountLocked = "Tài khoản đã bị khóa.";
    public const string TooManyFailedAttempts = "Bạn đã nhập sai mật khẩu 5 lần. Vui lòng thử lại sau 5 phút.";
    public const string AccountNotFound = "Không tìm thấy tài khoản.";
    public const string ProfileUpdated = "Đã lưu hồ sơ.";
    public const string ProfileUpdateFailed = "Không lưu được hồ sơ. Vui lòng thử lại.";
    public const string PasswordChanged = "Đã đổi mật khẩu.";
}
