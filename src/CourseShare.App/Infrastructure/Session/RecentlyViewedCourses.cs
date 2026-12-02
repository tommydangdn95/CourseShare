using System.Text.Json;

namespace CourseShare.App.Infrastructure.Session;

public sealed class RecentlyViewedCourses
{
    private const string SessionKey = "RecentlyViewedCourseIds";
    private const int MaximumCourseCount = 5;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public RecentlyViewedCourses(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ISession? CurrentSession
    {
        get
        {
            return _httpContextAccessor.HttpContext?.Session;
        }
    }

    public IReadOnlyList<Guid> GetCourseIds()
    {
        var storedValue = CurrentSession?.GetString(SessionKey);
        if (string.IsNullOrEmpty(storedValue))
        {
            return Array.Empty<Guid>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<Guid>>(storedValue) ?? new List<Guid>();
        }
        catch (JsonException)
        {
            return Array.Empty<Guid>();
        }
    }

    public void Add(Guid courseId)
    {
        var session = CurrentSession;
        if (session is null)
        {
            return;
        }

        var courseIds = GetCourseIds()
            .Where(existingId => existingId != courseId)
            .Prepend(courseId)
            .Take(MaximumCourseCount)
            .ToList();

        session.SetString(SessionKey, JsonSerializer.Serialize(courseIds));
    }
}
