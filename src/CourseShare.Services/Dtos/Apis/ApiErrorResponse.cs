namespace CourseShare.Services.Dtos.Apis;

public class ApiErrorResponse : ApiBaseResponse
{
    public IReadOnlyDictionary<string, string>? Errors { get; init; }
}
