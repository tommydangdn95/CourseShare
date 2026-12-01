namespace CourseShare.Services.Dtos;

public interface IResultData<out TData> : IResult
{
    TData? Data { get; }
}
