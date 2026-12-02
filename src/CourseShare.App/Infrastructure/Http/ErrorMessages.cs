namespace CourseShare.App.Infrastructure.Http;

public static class ErrorMessages
{
    public static string ForStatusCode(int statusCode)
    {
        switch (statusCode)
        {
            case StatusCodes.Status400BadRequest:
                return "Yêu cầu không hợp lệ hoặc phiên làm việc đã hết hạn. Vui lòng tải lại trang.";
            case StatusCodes.Status401Unauthorized:
                return "Vui lòng đăng nhập để tiếp tục.";
            case StatusCodes.Status403Forbidden:
                return "Bạn không có quyền thực hiện thao tác này.";
            case StatusCodes.Status404NotFound:
                return "Không tìm thấy dữ liệu.";
            case StatusCodes.Status405MethodNotAllowed:
                return "Thao tác không được hỗ trợ.";
            case StatusCodes.Status413PayloadTooLarge:
                return "File tải lên quá lớn.";
            default:
                return "Đã xảy ra lỗi. Vui lòng thử lại sau.";
        }
    }
}
