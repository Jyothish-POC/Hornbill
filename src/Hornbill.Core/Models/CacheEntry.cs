using System;

namespace Hornbill.Core.Models;

public class CacheEntry
{
    public required string Key { get; set; }
    public required byte[] Data { get; set; }
    public DateTime LastFetched { get; set; }
    public TimeSpan TTL { get; set; }
    public required string ApiEndpoint { get; set; }
}
