namespace CourseShare.Services.Dtos.Apis;

public class ApiBaseResponse
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public int StatusCode { get; init; }
}
