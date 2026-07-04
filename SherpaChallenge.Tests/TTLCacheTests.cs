using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace SherpaChallenge.Tests;

/// <summary>
/// Unit tests for <see cref="TTLCache{TKey, TValue}"/>.
/// </summary>
public class TTLCacheTests
{
    [Fact]
    public void TryGet_ReturnsValue_WhenKeyExists()
    {
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5));
        cache.Set("k", "v");

        var found = cache.TryGet("k", out var value);

        Assert.True(found);
        Assert.Equal("v", value);
    }

    [Fact]
    public void TryGet_ReturnsFalse_WhenKeyMissing()
    {
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5));

        var found = cache.TryGet("k", out _);

        Assert.False(found);
    }

    [Fact]
    public void TryGet_ReturnsFalse_WhenDefaultTtlExpired()
    {
        var time = new FakeTimeProvider();
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5), time);

        cache.Set("k", "v");
        time.Advance(TimeSpan.FromMinutes(6));

        var found = cache.TryGet("k", out _);

        Assert.False(found);
    }

    [Fact]
    public void TryGet_ReturnsFalse_WhenPerEntryTtlExpired()
    {
        var time = new FakeTimeProvider();
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(60), time);

        cache.Set("k", "v", ttl: TimeSpan.FromMinutes(2));
        time.Advance(TimeSpan.FromMinutes(3));

        var found = cache.TryGet("k", out _);

        Assert.False(found);
    }

    [Fact]
    public void Set_OverwritingKey_ResetsTtl()
    {
        var time = new FakeTimeProvider();
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5), time);

        cache.Set("k", "v1");
        time.Advance(TimeSpan.FromMinutes(4));
        cache.Set("k", "v2");
        time.Advance(TimeSpan.FromMinutes(3));

        var found = cache.TryGet("k", out var value);

        Assert.True(found);
        Assert.Equal("v2", value);
    }

    [Fact]
    public void Remove_ReturnsTrue_AndKeyIsGone()
    {
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5));
        cache.Set("k", "v");

        var removed = cache.Remove("k");
        var found = cache.TryGet("k", out _);

        Assert.True(removed);
        Assert.False(found);
    }

    [Fact]
    public void Remove_ReturnsFalse_WhenKeyDoesNotExist()
    {
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5));

        var removed = cache.Remove("missing");

        Assert.False(removed);
    }

    [Fact]
    public void CleanUp_RemovesOnlyExpiredEntries()
    {
        var time = new FakeTimeProvider();
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5), time);

        cache.Set("live", "a");
        cache.Set("dead", "b");
        time.Advance(TimeSpan.FromMinutes(3));
        cache.Set("live", "a");
        time.Advance(TimeSpan.FromMinutes(3));

        cache.CleanUp();

        Assert.True(cache.TryGet("live", out var liveVal));
        Assert.Equal("a", liveVal);
        Assert.False(cache.TryGet("dead", out _));
    }

    [Fact]
    public void Count_ReflectsOnlyLiveEntries()
    {
        var time = new FakeTimeProvider();
        var cache = new TTLCache<string, string>(TimeSpan.FromMinutes(5), time);

        cache.Set("a", "1");
        cache.Set("b", "2");
        cache.Set("c", "3");
        time.Advance(TimeSpan.FromMinutes(6));

        Assert.Equal(0, cache.Count);

        cache.Set("d", "4");

        Assert.Equal(1, cache.Count);
    }

    [Fact]
    public void Set_ConcurrentWrites_NoExceptionAndOneValueWins()
    {
        var cache = new TTLCache<string, string>(TimeSpan.FromHours(1));

        var task1 = Task.Run(() =>
        {
            for (int i = 0; i < 500; i++)
                cache.Set("key", "value-from-task-1");
        });
        var task2 = Task.Run(() =>
        {
            for (int i = 0; i < 500; i++)
                cache.Set("key", "value-from-task-2");
        });

        Task.WhenAll(task1, task2).GetAwaiter().GetResult();

        var found = cache.TryGet("key", out var val);

        Assert.True(found);
        Assert.True(val == "value-from-task-1" || val == "value-from-task-2",
            $"Expected one of the task values but got: {val}");
    }
}
