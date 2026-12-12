var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var pod = builder.Configuration["POD_NAME"] ?? Environment.MachineName;
var revision = builder.Configuration["COURSE_REVISION"] ?? "local";
var started = Environment.TickCount64;
app.MapGet("/livez", () => Results.Ok());
app.MapGet("/readyz", () => Environment.TickCount64 - started >= 2500
    ? Results.Ok()
    : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));
app.MapGet("/quote", () => Results.Ok(new { route = "Weekend train", priceInr = 750, pod, revision }));
app.Run();
