using System.Net;
using Microsoft.Data.Sqlite;

if (args.Length != 1)
    throw new ArgumentException("Usage: LinkShortener.dll /path/to/links.db");

var store = new SqliteLinkStore(Path.GetFullPath(args[0]));
store.Initialize();
var builder = WebApplication.CreateBuilder(Array.Empty<string>());
builder.WebHost.ConfigureKestrel(k =>
{
    k.Listen(IPAddress.Loopback, 0);
    k.Limits.MaxRequestBodySize = 8192;
});
await using var app = builder.Build();
app.Use(async (http, next) =>
{
    http.Response.Headers.CacheControl = "no-store";
    try
    {
        await next(http);
    }
    catch (SqliteException error) when (!http.Response.HasStarted && error.SqliteErrorCode is 5 or 6)
    {
        app.Logger.LogWarning("Link store temporarily busy. SQLite code {Code}", error.SqliteErrorCode);
        http.Response.Headers.RetryAfter = "1";
        await Results.Problem(statusCode: 503, title: "Link store temporarily busy").ExecuteAsync(http);
    }
});

app.MapPost("/links", (CreateLink request) =>
{
    if (!LinkRules.TryDestination(request.Destination, out var destination))
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["destination"] = ["Provide an absolute HTTP or HTTPS URL (up to 2048 characters), without credentials."]
        });
    var code = store.Create(destination);
    if (code is null)
        return Results.Problem(statusCode: 503, title: "Could not allocate a short code; retry.");
    var path = $"/r/{code}";
    return Results.Created(path, new { code, path });
});

app.MapGet("/r/{code}", (string code) =>
{
    if (!LinkRules.IsCode(code) || store.Resolve(code) is not { } destination)
        return Results.NotFound();
    return Results.Redirect(destination, permanent: false);
});

await app.StartAsync();
Console.WriteLine("LAB_URL " + app.Urls.Single());
await app.WaitForShutdownAsync();

sealed record CreateLink(string? Destination);
