namespace CourseShare.Services.Dtos;

public class Result : IResult
{
    public const string InvalidDataMessage = "Dữ liệu chưa hợp lệ. Vui lòng kiểm tra lại.";
    public const string DefaultNotFoundMessage = "Không tìm thấy dữ liệu.";
    public const string DefaultForbiddenMessage = "Bạn không có quyền thực hiện thao tác này.";

    private static readonly IReadOnlyDictionary<string, string> NoErrors = new Dictionary<string, string>();

    protected Result(bool isSuccess, string message, ResultErrorType errorType, IReadOnlyDictionary<string, string>? errors)
    {
        IsSuccess = isSuccess;
        Message = message;
        ErrorType = errorType;
        Errors = errors ?? NoErrors;
    }

    public bool IsSuccess { get; }
    public string Message { get; }
    public ResultErrorType ErrorType { get; }
    public IReadOnlyDictionary<string, string> Errors { get; }

    public static Result Success(string message = "") => new(true, message, ResultErrorType.None, null);

    public static Result Failed(string message) => new(false, message, ResultErrorType.BusinessRule, null);

    public static Result NotFound(string message = DefaultNotFoundMessage) => new(false, message, ResultErrorType.NotFound, null);

    public static Result Forbidden(string message = DefaultForbiddenMessage) => new(false, message, ResultErrorType.Forbidden, null);

    public static Result Conflict(string message) => new(false, message, ResultErrorType.Conflict, null);

    public static Result InvalidField(string fieldName, string message) =>
        InvalidFields(new Dictionary<string, string> { [fieldName] = message });

    public static Result InvalidFields(IReadOnlyDictionary<string, string> errors) =>
        new(false, InvalidDataMessage, ResultErrorType.InvalidField, errors);
}
