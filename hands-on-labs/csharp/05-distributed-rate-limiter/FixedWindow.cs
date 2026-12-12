using StackExchange.Redis;

internal static class FixedWindow
{
    private const string Script = """
        local raw = redis.call('GET', KEYS[1])
        if not raw then
          redis.call('SET', KEYS[1], '1', 'PX', ARGV[2])
          return {1, 1, tonumber(ARGV[2])}
        end
        local count = tonumber(raw)
        local ttl = redis.call('PTTL', KEYS[1])
        if not count or count < 1 or ttl < 0 then
          return {-1, 0, 0}
        end
        if count >= tonumber(ARGV[1]) then
          return {0, count, ttl}
        end
        return {1, redis.call('INCR', KEYS[1]), ttl}
        """;

    internal static async Task<(long Allowed, long Count, long RemainingMs)> Evaluate(
        IDatabase database, string key, int limit, int windowMs)
    {
        var result = await database.ScriptEvaluateAsync(Script,
            new RedisKey[] { key }, new RedisValue[] { limit, windowMs });
        var parts = (RedisResult[]?)result ?? throw new InvalidOperationException("Unexpected Redis reply.");
        return ((long)parts[0], (long)parts[1], (long)parts[2]);
    }
}
