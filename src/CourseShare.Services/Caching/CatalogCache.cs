using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace CourseShare.Services.Caching;

public sealed class CatalogCache : ICatalogCache
{
    private readonly IMemoryCache _memoryCache;
    private readonly object _listingsTokenLock = new();
    private CancellationTokenSource _listingsTokenSource = new();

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
        var options = CreateOptions(entry);
        _memoryCache.Set(entry.Key, value, options);
    }

    public void InvalidateCategories()
    {
        _memoryCache.Remove(CacheKeys.CategoriesAll);
    }

    public void InvalidateCourseListings()
    {
        CancellationTokenSource expiredTokenSource;
        lock (_listingsTokenLock)
        {
            expiredTokenSource = _listingsTokenSource;
            _listingsTokenSource = new CancellationTokenSource();
        }

        expiredTokenSource.Cancel();
        expiredTokenSource.Dispose();
    }

    public void InvalidateCourse(Guid courseId, string slug)
    {
        var detailKey = CacheKeys.CourseDetail(slug);
        var lessonsKey = CacheKeys.CourseLessons(courseId);
        _memoryCache.Remove(detailKey);
        _memoryCache.Remove(lessonsKey);
    }

    public void InvalidateCatalogFor(Guid courseId, string slug)
    {
        InvalidateCourse(courseId, slug);
        InvalidateCourseListings();
        InvalidateCategories();
    }

    private MemoryCacheEntryOptions CreateOptions(CacheEntry entry)
    {
        var options = new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = entry.AbsoluteExpiration };

        if (entry.SlidingExpiration.HasValue)
        {
            options.SlidingExpiration = entry.SlidingExpiration;
        }

        if (entry.BelongsToCourseListings)
        {
            lock (_listingsTokenLock)
            {
                var expirationToken = new CancellationChangeToken(_listingsTokenSource.Token);
                options.AddExpirationToken(expirationToken);
            }
        }

        return options;
    }
}
