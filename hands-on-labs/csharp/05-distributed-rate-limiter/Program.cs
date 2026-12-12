using System.Globalization;
using StackExchange.Redis;

const int limit = 4;
const int windowMs = 12_000;

var builder = WebApplication.CreateBuilder(args);
var backend = builder.Configuration["BackendId"] ?? "standalone";
var redisHost = builder.Configuration["RedisEndpoint"] ?? "localhost:6379";
var options = ConfigurationOptions.Parse(redisHost);
options.AbortOnConnectFail = false;
options.ConnectTimeout = 1_500;
options.ConnectRetry = 0;
options.SyncTimeout = 1_500;
options.AsyncTimeout = 1_500;
options.BacklogPolicy = BacklogPolicy.FailFast;
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(options));
var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { backend, status = "live" }));
app.MapPost("/admissions/{client}", async Task<IResult> (
    string client, HttpContext http) =>
{
    if (client.Length is < 1 or > 40 ||
        client.Any(ch => !(char.IsAsciiLetterOrDigit(ch) || ch == '-')))
        return Results.BadRequest(new { error = "Use a 1–40 character synthetic client ID." });

    try
    {
        var redis = http.RequestServices.GetRequiredService<IConnectionMultiplexer>();
        var decision = await FixedWindow.Evaluate(redis.GetDatabase(), $"course:lab05:v1:{client}", limit, windowMs);
        if (decision.Allowed is < 0 or > 1)
            return Results.Json(new { backend, error = "Limiter state unavailable." }, statusCode: 503);
        if (decision.Allowed == 0)
        {
            var retrySeconds = Math.Max(1, (decision.RemainingMs + 999) / 1000);
            http.Response.Headers["Retry-After"] = retrySeconds.ToString(CultureInfo.InvariantCulture);
            return Results.Json(new { backend, admitted = false, remaining = 0 }, statusCode: 429);
        }

        return Results.Ok(new { backend, admitted = true, remaining = limit - decision.Count });
    }
    catch (RedisException)
    {
        // An uncertain admission cannot be reported as successful in this lab.
        return Results.Json(new { backend, error = "Limiter temporarily unavailable." }, statusCode: 503);
    }
});

app.Run();
