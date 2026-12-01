namespace CourseShare.App.Infrastructure.Http;

public static class ErrorMessages
{
    public static string ForStatusCode(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "Yêu cầu không hợp lệ hoặc phiên làm việc đã hết hạn. Vui lòng tải lại trang.",
        StatusCodes.Status401Unauthorized => "Vui lòng đăng nhập để tiếp tục.",
        StatusCodes.Status403Forbidden => "Bạn không có quyền thực hiện thao tác này.",
        StatusCodes.Status404NotFound => "Không tìm thấy dữ liệu.",
        StatusCodes.Status405MethodNotAllowed => "Thao tác không được hỗ trợ.",
        StatusCodes.Status413PayloadTooLarge => "File tải lên quá lớn.",
        _ => "Đã xảy ra lỗi. Vui lòng thử lại sau."
    };
}
