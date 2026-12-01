using Microsoft.Extensions.Caching.Memory;

namespace Domain.Interfaces.Infrastructure;

/// <summary>
/// Represents a local in-memory cache with distributed synchronization
/// </summary>
public partial interface ISynchronizedMemoryCache : IMemoryCache
{
}