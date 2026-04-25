using System;
using System.Text.Json;
using Hornbill.Core.Interfaces;
namespace Hornbill.Http;

public class DefaultApiClient : IApiClient
{
    private readonly HttpClient _http;

    public DefaultApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<T> GetAsync<T>(string endpoint)
    {
        var json = await _http.GetStringAsync(endpoint);
        return JsonSerializer.Deserialize<T>(json)!;
    }
}
