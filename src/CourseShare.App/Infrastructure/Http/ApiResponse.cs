namespace CourseShare.App.Infrastructure.Http;

public sealed record ApiResponse(
    bool Success,
    string? Message,
    object? Data = null,
    IReadOnlyDictionary<string, string[]>? Errors = null);
