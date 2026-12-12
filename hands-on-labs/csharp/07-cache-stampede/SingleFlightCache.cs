using System.Collections.Concurrent;

internal sealed class SingleFlightCache(Func<string, CancellationToken, Task<string>> load)
{
    private readonly ConcurrentDictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _flights = new(StringComparer.Ordinal);

    internal Task<string> Get(string key, CancellationToken caller = default)
    {
        if (caller.IsCancellationRequested) return Task.FromCanceled<string>(caller);
        if (_values.TryGetValue(key, out var cached)) return Task.FromResult(cached);

        // GetOrAdd may construct competing entries. Only the stored Lazy runs the loader.
        Lazy<Task<string>>? candidate = null;
        candidate = new Lazy<Task<string>>(() => Fill(key, candidate!));
        var current = _flights.GetOrAdd(key, candidate);
        // Cancel only this caller's wait, not everyone else's shared load.
        return current.Value.WaitAsync(caller);
    }

    private async Task<string> Fill(string key, Lazy<Task<string>> self)
    {
        try
        {
            // A previous fill could finish after the caller's first cache lookup.
            if (_values.TryGetValue(key, out var cached)) return cached;

            using var budget = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var value = await load(key, budget.Token);
            _values[key] = value;
            return value;
        }
        finally
        {
            // Compare identity as well as key so this completion cannot remove a different flight.
            ((ICollection<KeyValuePair<string, Lazy<Task<string>>>>)_flights)
                .Remove(new KeyValuePair<string, Lazy<Task<string>>>(key, self));
        }
    }
}
