using System;
using Hornbill.Core.Engine;

namespace Hornbill;

public class HornbillClient
{
    private readonly CacheService _cache;

    public HornbillClient(CacheService cache)
    {
        _cache = cache;
    }

    public Task<T> GetAsync<T>(string key, string api, TimeSpan ttl)
    {
        return _cache.GetAsync<T>(key, api, ttl);
    }
}
