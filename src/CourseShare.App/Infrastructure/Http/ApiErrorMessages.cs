namespace CourseShare.App.Infrastructure.Http;

public static class ApiErrorMessages
{
    public static string ForStatusCode(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "Phiên làm việc đã hết hạn hoặc yêu cầu không hợp lệ. Vui lòng tải lại trang rồi thử lại.",
        StatusCodes.Status401Unauthorized => "Vui lòng đăng nhập để tiếp tục.",
        StatusCodes.Status403Forbidden => "Bạn không có quyền thực hiện thao tác này.",
        StatusCodes.Status404NotFound => "Không tìm thấy dữ liệu.",
        StatusCodes.Status405MethodNotAllowed => "Phương thức không được hỗ trợ.",
        StatusCodes.Status413PayloadTooLarge => "File quá lớn.",
        _ => "Đã xảy ra lỗi. Vui lòng thử lại sau."
    };
}
