using System;
using Hornbill.Core.Models;

namespace Hornbill.Core.Interfaces;

public interface ICacheStore
{
    Task SetAsync(string key, CacheEntry entry);
    Task<CacheEntry?> GetAsync(string key);
}
