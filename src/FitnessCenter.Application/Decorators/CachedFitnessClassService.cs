using FitnessCenter.Application.Interfaces;
using FitnessCenter.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace FitnessCenter.Application.Decorators;

public sealed class CachedFitnessClassService : IFitnessClassService, IClassCacheInvalidator
{
    private const string AllClassesCacheKey = "FitnessClasses:All";
    private const string ClassVersionCacheKey = "FitnessClasses:Version";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(2);

    private readonly IFitnessClassService _innerService;
    private readonly IMemoryCache _cache;
    private readonly IFitnessCenterLogger _logger;

    public CachedFitnessClassService(
        IFitnessClassService innerService,
        IMemoryCache cache,
        IFitnessCenterLogger logger)
    {
        _innerService = innerService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IReadOnlyList<FitnessClass>> GetAllClassesAsync(CancellationToken cancellationToken = default)
    {
        string key = $"{AllClassesCacheKey}:v{GetCacheVersion()}";
        if (_cache.TryGetValue(key, out IReadOnlyList<FitnessClass>? cached) && cached is not null)
        {
            _logger.LogInfo("CacheDecorator", $"Cache HIT for {key}");
            return cached;
        }

        _logger.LogInfo("CacheDecorator", $"Cache MISS for {key}");
        IReadOnlyList<FitnessClass> classes = await _innerService.GetAllClassesAsync(cancellationToken);
        _cache.Set(key, classes, CacheDuration);
        return classes;
    }

    public async Task<IReadOnlyList<FitnessClass>> FilterClassesAsync(
        int? trainerId,
        DateTime? date,
        CancellationToken cancellationToken = default)
    {
        string key = $"FitnessClasses:Filter:v{GetCacheVersion()}:{trainerId?.ToString() ?? "any"}:{date?.ToString("yyyyMMdd") ?? "any"}";
        if (_cache.TryGetValue(key, out IReadOnlyList<FitnessClass>? cached) && cached is not null)
        {
            _logger.LogInfo("CacheDecorator", $"Cache HIT for {key}");
            return cached;
        }

        _logger.LogInfo("CacheDecorator", $"Cache MISS for {key}");
        IReadOnlyList<FitnessClass> classes = await _innerService.FilterClassesAsync(trainerId, date, cancellationToken);
        _cache.Set(key, classes, CacheDuration);
        return classes;
    }

    public async Task<FitnessClass?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        string key = $"FitnessClasses:Id:v{GetCacheVersion()}:{id}";
        if (_cache.TryGetValue(key, out FitnessClass? cached))
        {
            _logger.LogInfo("CacheDecorator", $"Cache HIT for {key}");
            return cached;
        }

        _logger.LogInfo("CacheDecorator", $"Cache MISS for {key}");
        FitnessClass? fitnessClass = await _innerService.GetByIdAsync(id, cancellationToken);
        if (fitnessClass is not null)
        {
            _cache.Set(key, fitnessClass, CacheDuration);
        }

        return fitnessClass;
    }

    public async Task<FitnessClass> CreateClassAsync(
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        CancellationToken cancellationToken = default)
    {
        FitnessClass created = await _innerService.CreateClassAsync(
            classCode,
            title,
            trainerId,
            startTime,
            endTime,
            capacity,
            cancellationToken);

        InvalidateCache();
        return created;
    }

    public async Task UpdateClassAsync(
        int id,
        string classCode,
        string title,
        int trainerId,
        DateTime startTime,
        DateTime endTime,
        int capacity,
        CancellationToken cancellationToken = default)
    {
        await _innerService.UpdateClassAsync(
            id,
            classCode,
            title,
            trainerId,
            startTime,
            endTime,
            capacity,
            cancellationToken);

        InvalidateCache();
    }

    public async Task DeleteClassAsync(int id, CancellationToken cancellationToken = default)
    {
        await _innerService.DeleteClassAsync(id, cancellationToken);
        InvalidateCache();
    }

    public async Task CancelClassAsync(int id, string reason, CancellationToken cancellationToken = default)
    {
        await _innerService.CancelClassAsync(id, reason, cancellationToken);
        InvalidateCache();
    }

    public void InvalidateCache()
    {
        int nextVersion = GetCacheVersion() + 1;
        _cache.Set(ClassVersionCacheKey, nextVersion);
        _logger.LogInfo("CacheDecorator", $"Invalidated FitnessClasses cache (version -> {nextVersion}).");
    }

    private int GetCacheVersion()
    {
        return _cache.GetOrCreate(ClassVersionCacheKey, _ => 1);
    }
}
