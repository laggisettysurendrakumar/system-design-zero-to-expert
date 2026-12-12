using System.Diagnostics;
using System.Text.Json;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

if (args.Length != 1 || args[0] is not ("front" or "inventory"))
    throw new ArgumentException("Usage: TracingLab.dll front|inventory");
var service = args[0];
var front = service == "front";
var port = front ? 5090 : 5091;
using var source = new ActivitySource("Course.Tracing");
var builder = WebApplication.CreateBuilder(Array.Empty<string>());
builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(port));
builder.Services.AddHttpClient("inventory", client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:5091");
    client.Timeout = TimeSpan.FromSeconds(2);
});
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(service))
    .WithTracing(tracing => tracing
        .SetSampler(new ParentBasedSampler(new AlwaysOnSampler()))
        .AddAspNetCoreInstrumentation(options => options.Filter = context => context.Request.Path != "/health")
        .AddHttpClientInstrumentation()
        .AddSource(source.Name)
        .AddProcessor(new SimpleActivityExportProcessor(new JsonLineExporter(service))));

var app = builder.Build();
app.MapGet("/health", () => Results.Ok());
if (front)
{
    app.MapGet("/bookings/preview", async (IHttpClientFactory factory, CancellationToken cancelled) =>
    {
        using var quote = source.StartActivity("preview.check-stock");
        using var client = factory.CreateClient("inventory");
        try
        {
            using var reply = await client.GetAsync("/inventory/seat", cancelled);
            if (reply.IsSuccessStatusCode)
                return Results.Ok(new { available = true });
        }
        catch (HttpRequestException) { }
        catch (OperationCanceledException) when (!cancelled.IsCancellationRequested) { }
        quote?.SetStatus(ActivityStatusCode.Error, "inventory unavailable");
        return Results.Problem(statusCode: 503, title: "Inventory unavailable");
    });
}
else
{
    app.MapGet("/inventory/seat", () => Results.Ok(new { stock = 1 }));
}
app.Run();

sealed class JsonLineExporter(string service) : BaseExporter<Activity>
{
    public override ExportResult Export(in Batch<Activity> batch)
    {
        foreach (var span in batch)
        {
            // An explicit allowlist: no URLs, request headers, tags or payloads are exported.
            Console.WriteLine("SPAN " + JsonSerializer.Serialize(new
            {
                service,
                kind = span.Kind.ToString(),
                name = span.Kind == ActivityKind.Internal ? span.DisplayName : "http",
                trace = span.TraceId.ToHexString(),
                id = span.SpanId.ToHexString(),
                parent = span.ParentSpanId.ToHexString(),
                duration_ms = span.Duration.TotalMilliseconds,
                status = span.Status.ToString()
            }));
        }
        return ExportResult.Success;
    }
}
