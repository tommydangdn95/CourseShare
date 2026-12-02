namespace CourseShare.Services.Dtos;

public sealed class ResultData<TData> : Result, IResultData<TData>
{
    private ResultData(bool isSuccess, string message, ResultErrorType errorType,
        IReadOnlyDictionary<string, string>? errors, TData? data)
        : base(isSuccess, message, errorType, errors)
    {
        Data = data;
    }

    public TData? Data { get; }

    public static ResultData<TData> SuccessData(string message, TData data)
    {
        return new ResultData<TData>(true, message, ResultErrorType.None, null, data);
    }

    public static ResultData<TData> SuccessData(TData data)
    {
        return SuccessData(string.Empty, data);
    }

    public static ResultData<TData> From(IResult failedResult)
    {
        return new ResultData<TData>(false, failedResult.Message, failedResult.ErrorType, failedResult.Errors, default);
    }

    public new static ResultData<TData> Failed(string message)
    {
        return new ResultData<TData>(false, message, ResultErrorType.BusinessRule, null, default);
    }

    public new static ResultData<TData> NotFound(string message = DefaultNotFoundMessage)
    {
        return new ResultData<TData>(false, message, ResultErrorType.NotFound, null, default);
    }

    public new static ResultData<TData> Forbidden(string message = DefaultForbiddenMessage)
    {
        return new ResultData<TData>(false, message, ResultErrorType.Forbidden, null, default);
    }

    public new static ResultData<TData> Conflict(string message)
    {
        return new ResultData<TData>(false, message, ResultErrorType.Conflict, null, default);
    }

    public new static ResultData<TData> InvalidField(string fieldName, string message)
    {
        var errors = SingleFieldError(fieldName, message);
        return InvalidFields(errors);
    }

    public new static ResultData<TData> InvalidFields(IReadOnlyDictionary<string, string> errors)
    {
        return new ResultData<TData>(false, InvalidDataMessage, ResultErrorType.InvalidField, errors, default);
    }
}
