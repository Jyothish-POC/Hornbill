using System;

namespace Hornbill.Core.Interfaces;

public interface IApiClient
{
    Task<T> GetAsync<T>(string endpoint);
}
