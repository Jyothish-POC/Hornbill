using System;
using System.Text.Json;
using Hornbill.Core.Interfaces;
using Hornbill.Core.Models;

namespace Hornbill.Storage;

public class FileCacheStore : ICacheStore
{
    private readonly string _basePath;

    public FileCacheStore(string basePath)
    {
        _basePath = basePath;
        Directory.CreateDirectory(_basePath);
    }

    public async Task SetAsync(string key, CacheEntry entry)
    {
        var path = Path.Combine(_basePath, key + ".json");
        var json = JsonSerializer.Serialize(entry);
        await File.WriteAllTextAsync(path, json);
    }

    public async Task<CacheEntry?> GetAsync(string key)
    {
        var path = Path.Combine(_basePath, key + ".json");

        if (!File.Exists(path))
            return null;

        var json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<CacheEntry>(json);
    }
}
