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

    public static ResultData<TData> SuccessData(string message, TData data) =>
        new(true, message, ResultErrorType.None, null, data);

    public static ResultData<TData> SuccessData(TData data) => SuccessData(string.Empty, data);

    public static ResultData<TData> From(IResult failedResult) =>
        new(false, failedResult.Message, failedResult.ErrorType, failedResult.Errors, default);
}
