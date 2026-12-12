if (args is ["--probe"])
{
    using var probe = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
    try
    {
        using var reply = await probe.GetAsync("http://127.0.0.1:8080/healthz");
        return reply.IsSuccessStatusCode ? 0 : 1;
    }
    catch (HttpRequestException) { return 1; }
    catch (TaskCanceledException) { return 1; }
}

var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/healthz", () => Results.Ok());
app.MapGet("/quote", () => Results.Ok(new { price = 750, currency = "INR" }));
app.MapGet("/quote/fault", () => Results.Problem(statusCode: 503, title: "Synthetic failure"));
await app.RunAsync();
return 0;
