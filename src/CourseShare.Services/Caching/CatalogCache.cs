using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;

namespace CourseShare.Services.Caching;

public sealed class CatalogCache : ICatalogCache
{
    private readonly IMemoryCache _memoryCache;

    public CatalogCache(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public bool TryGetValue<TValue>(CacheEntry entry, [NotNullWhen(true)] out TValue? value)
    {
        if (_memoryCache.TryGetValue(entry.Key, out TValue? cachedValue) && cachedValue is not null)
        {
            value = cachedValue;
            return true;
        }

        value = default;
        return false;
    }

    public void Set<TValue>(CacheEntry entry, TValue value)
    {
        var options = new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = entry.AbsoluteExpiration };
        _memoryCache.Set(entry.Key, value, options);
    }

    public void InvalidateCourse(Guid courseId)
    {
        var detailKey = CacheKeys.CourseDetail(courseId);
        var lessonsKey = CacheKeys.CourseLessons(courseId);
        _memoryCache.Remove(detailKey);
        _memoryCache.Remove(lessonsKey);
    }
}
