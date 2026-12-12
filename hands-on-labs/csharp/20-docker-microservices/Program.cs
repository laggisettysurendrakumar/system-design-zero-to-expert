using System.Net;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);
var role = builder.Configuration["ROLE"];
if (role is not ("catalog" or "booking"))
    throw new InvalidOperationException("ROLE must be catalog or booking.");

if (role == "booking")
{
    if (!Uri.TryCreate(builder.Configuration["CATALOG_URL"], UriKind.Absolute, out var catalog) ||
        catalog.Scheme != "http")
        throw new InvalidOperationException("Set CATALOG_URL to the lab catalog service's HTTP base URL.");
    builder.Services.AddHttpClient("catalog", client =>
    {
        client.BaseAddress = catalog;
        client.Timeout = TimeSpan.FromSeconds(2);
    });
}
var app = builder.Build();
app.MapGet("/healthz", () => Results.Ok(new { service = role }));
if (role == "catalog")
{
    app.MapGet("/items/{id:int}", (int id) => id == 42
        ? Results.Ok(new Item(42, "Weekend train", 750))
        : Results.NotFound());
}
else
{
    app.MapGet("/quotes/{id:int}", async (int id, IHttpClientFactory factory, CancellationToken cancelled) =>
    {
        using var client = factory.CreateClient("catalog");
        try
        {
            using var reply = await client.GetAsync($"/items/{id}", cancelled);
            if (reply.StatusCode == HttpStatusCode.NotFound)
                return Results.NotFound();
            if (reply.IsSuccessStatusCode &&
                await reply.Content.ReadFromJsonAsync<Item>(cancellationToken: cancelled) is { } item)
                return Results.Ok(new { item.Id, item.Name, priceInr = item.PriceInr, currency = "INR" });
        }
        catch (HttpRequestException) { }
        catch (System.Text.Json.JsonException) { }
        catch (OperationCanceledException) when (!cancelled.IsCancellationRequested) { }
        return Results.Problem(statusCode: 503, title: "Catalog unavailable");
    });
}
app.Run();

sealed record Item(int Id, string Name, int PriceInr);
