namespace CourseShare.Service.Common;

public class Result
{
    private static readonly IReadOnlyDictionary<string, string[]> NoFieldErrors = new Dictionary<string, string[]>();

    protected Result(bool succeeded, ServiceError error, string? message, IReadOnlyDictionary<string, string[]>? fieldErrors)
    {
        Succeeded = succeeded;
        Error = error;
        Message = message;
        FieldErrors = fieldErrors ?? NoFieldErrors;
    }

    public bool Succeeded { get; }
    public ServiceError Error { get; }
    public string? Message { get; }
    public IReadOnlyDictionary<string, string[]> FieldErrors { get; }

    public static Result Success(string? message = null) => new(true, ServiceError.None, message, null);

    public static Result Failure(ServiceError error, string message) => new(false, error, message, null);

    public static Result NotFound(string message = ResultMessages.NotFound) => Failure(ServiceError.NotFound, message);

    public static Result Forbidden(string message = ResultMessages.Forbidden) => Failure(ServiceError.Forbidden, message);

    public static Result Conflict(string message) => Failure(ServiceError.Conflict, message);

    public static Result Invalid(string message) => Failure(ServiceError.Validation, message);

    public static Result InvalidField(string fieldName, string message) =>
        InvalidFields(new Dictionary<string, string[]> { [fieldName] = new[] { message } });

    public static Result InvalidFields(IReadOnlyDictionary<string, string[]> fieldErrors) =>
        new(false, ServiceError.Validation, ResultMessages.ValidationFailed, fieldErrors);
}

public sealed class Result<TValue> : Result
{
    private Result(bool succeeded, TValue? value, ServiceError error, string? message,
        IReadOnlyDictionary<string, string[]>? fieldErrors)
        : base(succeeded, error, message, fieldErrors)
    {
        Value = value;
    }

    public TValue? Value { get; }

    public static Result<TValue> Success(TValue value, string? message = null) =>
        new(true, value, ServiceError.None, message, null);

    public static Result<TValue> From(Result failedResult) =>
        new(false, default, failedResult.Error, failedResult.Message, failedResult.FieldErrors);
}
