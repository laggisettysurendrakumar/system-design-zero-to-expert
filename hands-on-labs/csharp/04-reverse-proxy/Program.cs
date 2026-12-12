var mode = args.FirstOrDefault() ?? "proxy";
var port = mode switch
{
    "proxy" => 5084,
    "catalog" => 5085,
    "inventory" => 5086,
    _ => throw new ArgumentException("Use proxy, catalog, or inventory.")
};

var builder = WebApplication.CreateBuilder(args.Skip(1).ToArray());
builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(port));
if (mode == "proxy")
    builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();
app.MapGet("/healthz", () => Results.Ok(new { mode }));

if (mode == "proxy")
    app.MapReverseProxy();
else if (mode == "catalog")
    app.MapGet("/items", IResult (string? item, HttpRequest request) => item == "evt-10"
        ? Results.Ok(new { service = "catalog", item, name = "Example concert",
            receivedCredentials = request.Headers.ContainsKey("Authorization") || request.Headers.ContainsKey("Cookie") })
        : Results.NotFound(new { service = "catalog", error = "Unknown item." }));
else
    app.MapGet("/availability", () => Results.Ok(new
    {
        service = "inventory", item = "evt-10", availableSeats = 3, authoritative = false
    }));

app.Run();
