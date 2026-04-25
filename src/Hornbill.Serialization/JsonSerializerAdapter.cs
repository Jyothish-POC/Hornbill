using System;
using System.Text.Json;
using Hornbill.Core.Interfaces;

namespace Hornbill.Serialization;

public class JsonSerializerAdapter : ISerializer
{
    public byte[] Serialize<T>(T data)
        => JsonSerializer.SerializeToUtf8Bytes(data);

    public T Deserialize<T>(byte[] bytes)
        => JsonSerializer.Deserialize<T>(bytes)!;
}
