using System.Text.Json;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var options = ConfigurationOptions.Parse(builder.Configuration["RedisEndpoint"] ?? "localhost:6379");
options.AbortOnConnectFail = false;
options.ConnectTimeout = 1_500;
options.ConnectRetry = 0;
options.AsyncTimeout = 1_500;
options.SyncTimeout = 1_500;
options.BacklogPolicy = BacklogPolicy.FailFast;

using var redis = await ConnectionMultiplexer.ConnectAsync(options);
using var sourceSlots = new SemaphoreSlim(4);
var cache = redis.GetDatabase();
var source = new DemoCatalog();
var ttl = TimeSpan.FromSeconds(5);
var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { status = "live" }));
app.MapGet("/diagnostics", () => Results.Ok(new { sourceReads = source.ReadCount }));
app.MapGet("/catalog/{id}", async Task<IResult> (string id, CancellationToken cancellationToken) =>
{
    if (id.Length is < 1 or > 32 || id.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '-')))
        return Results.BadRequest(new { error = "Use a synthetic event ID." });

    RedisKey key = $"course:lab06:public-catalog:v1:{id}";
    var cacheUsable = true;
    try
    {
        var cached = await cache.StringGetAsync(key);
        if (cached.HasValue)
        {
            var item = JsonSerializer.Deserialize<CatalogItem>(cached.ToString());
            if (item is not null && item.Id == id &&
                !string.IsNullOrWhiteSpace(item.Title) && !string.IsNullOrWhiteSpace(item.Venue))
                return Results.Ok(new CatalogResponse("cache", item, source.ReadCount));
        }
    }
    catch (RedisException) { cacheUsable = false; }
    catch (JsonException) { /* Treat unreadable demo cache entries as a miss. */ }

    if (!await sourceSlots.WaitAsync(0, cancellationToken))
        return Results.Json(new { error = "Catalog source is busy." }, statusCode: 503);

    CatalogItem? loaded;
    try
    {
        loaded = await source.Read(id, cancellationToken);
    }
    finally
    {
        sourceSlots.Release();
    }

    if (loaded is null)
        return Results.NotFound(new { error = "Event not found." });

    if (cacheUsable)
    {
        try
        {
            await cache.StringSetAsync(key, JsonSerializer.Serialize(loaded), ttl);
        }
        catch (RedisException) { cacheUsable = false; }
    }

    return Results.Ok(new CatalogResponse(cacheUsable ? "source" : "source-fallback", loaded, source.ReadCount));
});
await app.RunAsync();

sealed record CatalogItem(string Id, string Title, string Venue);
sealed record CatalogResponse(string ServedFrom, CatalogItem Item, int SourceReads);

sealed class DemoCatalog
{
    private int _reads;
    public int ReadCount => Volatile.Read(ref _reads);

    public async Task<CatalogItem?> Read(string id, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _reads);
        // Intentional bounded stall: this is a synthetic origin, not a database.
        await Task.Delay(40, cancellationToken);
        return id switch
        {
            "evt-10" => new(id, "Example concert", "Demo theater"),
            "evt-11" => new(id, "Example matinee", "Demo hall"),
            _ => null
        };
    }
}
