using System.Diagnostics;
using Npgsql;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using StackExchange.Redis;

var role = Environment.GetEnvironmentVariable("ROLE");
if (role is not ("orders" or "inventory" or "payments"))
    throw new InvalidOperationException("Set ROLE with the lab Compose file.");
var b = WebApplication.CreateBuilder(args);
b.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = 8192);
b.Services.AddSingleton(_ => NpgsqlDataSource.Create(Bus.Require("PG_CONNECTION")));
b.Services.AddSingleton(sp => new Store(sp.GetRequiredService<NpgsqlDataSource>(), role));
b.Services.AddSingleton(new BusSettings(role,
    Environment.GetEnvironmentVariable("CRASH_ON_RELEASE") == "1"));
b.Services.AddHostedService<Bus>();
b.Services.AddOpenTelemetry().ConfigureResource(r => r.AddService(role))
    .WithTracing(t => t.AddAspNetCoreInstrumentation(o => o.Filter = h => h.Request.Path != "/healthz")
        .AddSource(Bus.Source.Name).SetSampler(new ParentBasedSampler(new AlwaysOnSampler()))
        .AddProcessor(new SimpleActivityExportProcessor(new SpanLog(role))));
await using var app = b.Build();
var db = app.Services.GetRequiredService<Store>();
await db.Initialize(app.Lifetime.ApplicationStopping);
app.MapGet("/healthz", () => Results.Ok(new { service = role }));

if (role == "orders")
{
    app.MapPost("/orders/{id}", async (string id, OrderInput body, CancellationToken ct) =>
    {
        if (id.Length is < 1 or > 32 ||
            !id.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-') ||
            body.Quantity is < 1 or > 5)
            return Results.BadRequest(new { error = "Use a lowercase ID and quantity 1–5." });
        return await db.Create(id, body, ct) ? Results.Accepted($"/orders/{id}") : Results.Conflict();
    });
    app.MapGet("/orders/{id}", async (string id, CancellationToken ct) =>
        await db.OrderStatus(id, ct) is { } status ? Results.Ok(new { id, status }) : Results.NotFound());
}
if (role == "inventory")
{
    var settings = ConfigurationOptions.Parse(Bus.Require("REDIS_ENDPOINT"));
    settings.AbortOnConnectFail = false;
    settings.AsyncTimeout = 1200;
    settings.ConnectTimeout = 2400;
    using var redis = await ConnectionMultiplexer.ConnectAsync(settings);
    var cache = redis.GetDatabase();
    app.MapGet("/lab/stock", async (CancellationToken ct) => Results.Ok(new { available = await db.Available(ct) }));
    app.MapGet("/catalog/train", async (CancellationToken ct) =>
    {
        const string key = "course:catalog:train";
        try
        {
            var hit = await cache.StringGetAsync(key);
            if (hit.HasValue) return Results.Ok(new { name = hit.ToString(), cache = "hit" });
        }
        catch (RedisException)
        {
            return Results.Ok(new { name = await db.ProductName(ct), cache = "bypass" });
        }
        var name = await db.ProductName(ct);
        try { await cache.StringSetAsync(key, name, expiry: TimeSpan.FromMinutes(1)); }
        catch (RedisException) { return Results.Ok(new { name, cache = "bypass" }); }
        return Results.Ok(new { name, cache = "miss" });
    });
    await app.RunAsync();
    return;
}
await app.RunAsync();

sealed record OrderInput(int Quantity, bool Decline);
sealed class SpanLog(string role) : BaseExporter<Activity>
{
    public override ExportResult Export(in Batch<Activity> batch)
    {
        foreach (var a in batch)
            if (a.Source.Name == Bus.Source.Name)
                Console.WriteLine($"COURSE_TRACE {role} {a.DisplayName} {a.TraceId.ToHexString()} {a.ParentSpanId.ToHexString()}");
        return ExportResult.Success;
    }
}
