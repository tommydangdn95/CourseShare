using System.Diagnostics.CodeAnalysis;

namespace CourseShare.Services.Caching;

public interface ICatalogCache
{
    bool TryGetValue<TValue>(CacheEntry entry, [NotNullWhen(true)] out TValue? value);

    void Set<TValue>(CacheEntry entry, TValue value);

    void InvalidateCourse(Guid courseId);
}
