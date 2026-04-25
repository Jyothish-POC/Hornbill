using System;
using Hornbill.Core.Interfaces;
using Hornbill.Core.Models;

namespace Hornbill.Core.Engine;

public class CacheService
{
    private readonly ICacheStore _store;
    private readonly IApiClient _api;
    private readonly ISerializer _serializer;

    public CacheService(ICacheStore store, IApiClient api, ISerializer serializer)
    {
        _store = store;
        _api = api;
        _serializer = serializer;
    }

    public async Task<T> GetAsync<T>(string key, string api, TimeSpan ttl)
    {
        var entry = await _store.GetAsync(key);

        if (entry != null)
        {
            var expired = DateTime.UtcNow - entry.LastFetched > entry.TTL;

            if (!expired)
                return _serializer.Deserialize<T>(entry.Data);

            _ = RefreshAsync<T>(key, api, ttl);
            return _serializer.Deserialize<T>(entry.Data);
        }

        return await FetchAndStore<T>(key, api, ttl);
    }

    private async Task<T> FetchAndStore<T>(string key, string api, TimeSpan ttl)
    {
        var data = await _api.GetAsync<T>(api);

        var entry = new CacheEntry
        {
            Key = key,
            Data = _serializer.Serialize(data),
            LastFetched = DateTime.UtcNow,
            TTL = ttl,
            ApiEndpoint = api
        };

        await _store.SetAsync(key, entry);
        return data;
    }

    private async Task RefreshAsync<T>(string key, string api, TimeSpan ttl)
    {
        try
        {
            await FetchAndStore<T>(key, api, ttl);
        }
        catch
        {
            // ignore for MVP
        }
    }
}
