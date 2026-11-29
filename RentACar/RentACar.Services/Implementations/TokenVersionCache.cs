using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;

namespace RentACar.Services.Implementations;

public class TokenVersionCache
{
    private readonly IMemoryCache _cache;
    private readonly TimeSpan _duration;
    private readonly ConcurrentDictionary<int, long> _generations = new();

    public TokenVersionCache(IMemoryCache cache, TimeSpan duration)
    {
        _cache = cache;
        _duration = duration;
    }

    public async Task<int?> GetOrLoadAsync(int userId, Func<Task<int?>> load)
    {
        var generation = _generations.GetValueOrDefault(userId);

        if (_cache.TryGetValue(Key(userId), out CachedVersion? cached) && cached!.Generation == generation)
        {
            return cached.Version;
        }

        var version = await load();
        _cache.Set(Key(userId), new CachedVersion(generation, version), _duration);

        return version;
    }

    public void Invalidate(int userId)
    {
        _generations.AddOrUpdate(userId, 1, (_, generation) => generation + 1);
        _cache.Remove(Key(userId));
    }

    private static string Key(int userId) => $"user-token-version:{userId}";

    private record CachedVersion(long Generation, int? Version);
}
