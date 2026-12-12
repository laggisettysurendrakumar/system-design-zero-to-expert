var builder = WebApplication.CreateBuilder(args);
var instance = builder.Configuration["BackendId"] ?? "standalone";
var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { status = "ready" }));
app.MapGet("/backend", () => Results.Ok(new { backend = instance, route = "catalog" }));
app.Run();
