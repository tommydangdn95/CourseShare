namespace CourseShare.Services.Dtos;

public interface IResult
{
    bool IsSuccess { get; }
    string Message { get; }
    ResultErrorType ErrorType { get; }
    IReadOnlyDictionary<string, string> Errors { get; }
}
