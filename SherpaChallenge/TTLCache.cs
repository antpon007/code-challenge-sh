using System;

namespace SherpaChallenge;

/// <summary>
/// A generic in-memory cache where each entry expires after a configurable time-to-live (TTL). Must be thread safe
/// </summary>
public class TTLCache<TKey, TValue> where TKey : notnull
{
    /// <summary>
    /// Creates a new TTL cache with the specified default time-to-live.
    /// </summary>
    /// <param name="defaultTtl">The default TTL applied to entries when no per-entry TTL is specified.</param>
    /// <param name="timeProvider">Optional time provider for testability. Defaults to <see cref="TimeProvider.System"/>.</param>
    public TTLCache(TimeSpan defaultTtl, TimeProvider? timeProvider = null)
    {
    }

    /// <summary>
    /// Stores a value in the cache with an absolute expiry of now + <paramref name="ttl"/>.
    /// If the key already exists, its value and expiry are overwritten.
    /// </summary>
    /// <param name="key">The cache key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="ttl">Optional per-entry TTL. If null, the default TTL is used.</param>
    public void Set(TKey key, TValue value, TimeSpan? ttl = null)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Attempts to retrieve a value from the cache. Returns false if the key is missing or expired.
    /// Does not remove expired entries — use <see cref="CleanUp"/> for that.
    /// </summary>
    /// <param name="key">The cache key to look up.</param>
    /// <param name="value">The cached value, if found and not expired.</param>
    /// <returns>True if the key exists and has not expired; otherwise false.</returns>
    public bool TryGet(TKey key, out TValue value)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Removes the entry with the specified key, regardless of whether it has expired.
    /// </summary>
    /// <param name="key">The cache key to remove.</param>
    /// <returns>True if the key was present and removed; otherwise false.</returns>
    public bool Remove(TKey key)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Removes all entries whose expiry time is in the past.
    /// </summary>
    public void CleanUp()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Gets the number of entries that are not expired at the moment of the call.
    /// </summary>
    public int Count => throw new NotImplementedException();
}
