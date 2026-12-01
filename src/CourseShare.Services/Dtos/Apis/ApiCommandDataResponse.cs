namespace CourseShare.Services.Dtos.Apis;

public class ApiCommandDataResponse<TData> : ApiCommandResponse
{
    public TData? Data { get; init; }
}
