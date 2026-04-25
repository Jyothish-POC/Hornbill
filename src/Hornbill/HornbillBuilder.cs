using System;
using Hornbill.Core.Engine;
using Hornbill.Http;
using Hornbill.Serialization;
using Hornbill.Storage;

namespace Hornbill;

public static class HornbillBuilder
{
    public static HornbillClient Create(string cachePath)
    {
        var store = new FileCacheStore(cachePath);
        var api = new DefaultApiClient(new HttpClient());
        var serializer = new JsonSerializerAdapter();

        var cacheService = new CacheService(store, api, serializer);

        return new HornbillClient(cacheService);
    }
}
