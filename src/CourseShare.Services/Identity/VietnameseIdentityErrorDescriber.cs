using Microsoft.AspNetCore.Identity;

namespace CourseShare.Services.Identity;

public sealed class VietnameseIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
    {
        return Describe(nameof(DuplicateEmail), $"Email {email} đã được sử dụng.");
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return Describe(nameof(DuplicateUserName), $"Email {userName} đã được sử dụng.");
    }

    public override IdentityError InvalidEmail(string? email)
    {
        return Describe(nameof(InvalidEmail), "Email không hợp lệ.");
    }

    public override IdentityError InvalidUserName(string? userName)
    {
        return Describe(nameof(InvalidUserName), "Email không hợp lệ.");
    }

    public override IdentityError PasswordTooShort(int length)
    {
        return Describe(nameof(PasswordTooShort), $"Mật khẩu phải có ít nhất {length} ký tự.");
    }

    public override IdentityError PasswordRequiresDigit()
    {
        return Describe(nameof(PasswordRequiresDigit), "Mật khẩu phải có ít nhất 1 chữ số.");
    }

    public override IdentityError PasswordRequiresLower()
    {
        return Describe(nameof(PasswordRequiresLower), "Mật khẩu phải có ít nhất 1 chữ thường.");
    }

    public override IdentityError PasswordRequiresUpper()
    {
        return Describe(nameof(PasswordRequiresUpper), "Mật khẩu phải có ít nhất 1 chữ hoa.");
    }

    public override IdentityError PasswordRequiresNonAlphanumeric()
    {
        return Describe(nameof(PasswordRequiresNonAlphanumeric), "Mật khẩu phải có ít nhất 1 ký tự đặc biệt.");
    }

    public override IdentityError PasswordMismatch()
    {
        return Describe(nameof(PasswordMismatch), "Mật khẩu hiện tại không đúng.");
    }

    public override IdentityError UserLockoutNotEnabled()
    {
        return Describe(nameof(UserLockoutNotEnabled), "Tài khoản này không hỗ trợ khóa.");
    }

    public override IdentityError ConcurrencyFailure()
    {
        return Describe(nameof(ConcurrencyFailure), "Dữ liệu đã bị thay đổi bởi người khác. Vui lòng tải lại trang.");
    }

    public override IdentityError DefaultError()
    {
        return Describe(nameof(DefaultError), "Đã xảy ra lỗi. Vui lòng thử lại.");
    }

    private static IdentityError Describe(string code, string description)
    {
        var error = new IdentityError
        {
            Code = code,
            Description = description
        };
        return error;
    }
}
