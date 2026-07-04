using System;
using System.Collections.Generic;

namespace SherpaChallenge;

/// <summary>
/// A generic in-memory cache where each entry expires after a configurable time-to-live (TTL). Must be thread safe
/// </summary>
public class TTLCache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, (TValue Value, DateTimeOffset ExpiresAt)> _keysStore = new();
    private readonly TimeSpan _defaultTtl;
    private readonly TimeProvider _timeProvider;
    private readonly object _lock = new();

    /// <summary>
    /// Creates a new TTL cache with the specified default time-to-live.
    /// </summary>
    /// <param name="defaultTtl">The default TTL applied to entries when no per-entry TTL is specified.</param>
    /// <param name="timeProvider">Optional time provider for testability. Defaults to <see cref="TimeProvider.System"/>.</param>
    public TTLCache(TimeSpan defaultTtl, TimeProvider? timeProvider = null)
    {
        _defaultTtl = defaultTtl;
        _timeProvider = timeProvider ?? TimeProvider.System;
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
        var expiresTime = _timeProvider.GetUtcNow() + (ttl ?? _defaultTtl);
        lock (_lock)
        {
            _keysStore[key] = (value, expiresTime);
        }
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
        lock (_lock)
        {
            if (_keysStore.TryGetValue(key, out var _key))
            {
                if (_timeProvider.GetUtcNow() < _key.ExpiresAt)
                {
                    value = _key.Value;
                    return true;
                }
            }
        }

        value = default(TValue);
        return false;
    }

    /// <summary>
    /// Removes the entry with the specified key, regardless of whether it has expired.
    /// </summary>
    /// <param name="key">The cache key to remove.</param>
    /// <returns>True if the key was present and removed; otherwise false.</returns>
    public bool Remove(TKey key)
    {
        lock (_lock)
        {
            return _keysStore.Remove(key);
        }
    }

    /// <summary>
    /// Removes all entries whose expiry time is in the past.
    /// </summary>
    public void CleanUp()
    {
        var now = _timeProvider.GetUtcNow();
        lock (_lock)
        {
            var expireds = new List<TKey>();
            foreach (var item in _keysStore)
            {
                if (item.Value.ExpiresAt <= now)
                    expireds.Add(item.Key);
            }
            foreach (var key in expireds)
                _keysStore.Remove(key);
        }
    }

    /// <summary>
    /// Gets the number of entries that are not expired at the moment of the call.
    /// </summary>
    public int Count
    {
        get
        {
            var now = _timeProvider.GetUtcNow();
            lock (_lock)
            {
                int count = 0;
                foreach (var item in _keysStore)
                {
                    if (item.Value.ExpiresAt > now)
                        count++;
                }
                return count;
            }
        }
    }
}
