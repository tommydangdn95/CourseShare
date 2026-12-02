using System.Diagnostics.CodeAnalysis;

namespace CourseShare.Services.Caching;

public interface ICatalogCache
{
    bool TryGetValue<TValue>(CacheEntry entry, [NotNullWhen(true)] out TValue? value);

    void Set<TValue>(CacheEntry entry, TValue value);

    void InvalidateCategories();

    void InvalidateCourseListings();

    void InvalidateCourse(Guid courseId, string slug);

    void InvalidateCatalogFor(Guid courseId, string slug);
}
