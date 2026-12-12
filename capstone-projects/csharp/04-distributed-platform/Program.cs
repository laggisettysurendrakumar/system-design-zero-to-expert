using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

const string issuer = "urn:course:local-issuer";
const string audience = "urn:course:gateway";
var keyBytes = Convert.FromBase64String(Required("GATEWAY_KEY"));
if (keyBytes.Length < 32) throw new InvalidOperationException("Provide at least 32 bytes for the local lab key.");
var key = new SymmetricSecurityKey(keyBytes);
if (args is ["mint", var scope] && scope is "shop:read" or "shop:write")
{
    var now = DateTime.UtcNow;
    var token = new JwtSecurityToken(issuer, audience,
        [new Claim(JwtRegisteredClaimNames.Sub, "synthetic-learner"), new Claim("scope", scope)],
        now, now.AddMinutes(8), new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
    Console.WriteLine(new JwtSecurityTokenHandler().WriteToken(token));
    return;
}
if (args.Length != 0) throw new ArgumentException("Run the gateway or use mint shop:read|shop:write.");

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(k => k.Limits.MaxRequestBodySize = 8192);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true, ValidIssuer = issuer,
        ValidateAudience = true, ValidAudience = audience,
        ValidateLifetime = true, RequireExpirationTime = true,
        RequireSignedTokens = true, ValidateIssuerSigningKey = true,
        IssuerSigningKey = key, ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ClockSkew = TimeSpan.FromSeconds(5)
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("read", p => p.RequireAuthenticatedUser().RequireClaim("scope", "shop:read", "shop:write"));
    options.AddPolicy("write", p => p.RequireAuthenticatedUser().RequireClaim("scope", "shop:write"));
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("traffic", _ => RateLimitPartition.GetFixedWindowLimiter("lab",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 30, Window = TimeSpan.FromSeconds(1), QueueLimit = 0 }));
});
Client("orders", "ORDERS_URL");
Client("inventory", "INVENTORY_URL");
builder.Services.AddOpenTelemetry().ConfigureResource(r => r.AddService("gateway"))
    .WithTracing(t => t.AddAspNetCoreInstrumentation(o => o.Filter = h => h.Request.Path.StartsWithSegments("/api"))
        .AddHttpClientInstrumentation()
        .SetSampler(new ParentBasedSampler(new AlwaysOnSampler()))
        .AddProcessor(new SimpleActivityExportProcessor(new TraceLine())));
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/healthz", () => Results.Ok());
var api = app.MapGroup("/api").RequireRateLimiting("traffic");
api.MapGet("/orders/{id}", (string id, IHttpClientFactory factory, HttpContext context) =>
    Valid(id) ? Forward(factory, "orders", HttpMethod.Get, $"/orders/{id}", null, context) :
                Task.FromResult(Results.NotFound())).RequireAuthorization("read");
api.MapGet("/catalog/train", (IHttpClientFactory factory, HttpContext context) =>
    Forward(factory, "inventory", HttpMethod.Get, "/catalog/train", null, context)).RequireAuthorization("read");
api.MapPost("/orders/{id}", (string id, PlaceOrder order, IHttpClientFactory factory, HttpContext context) =>
    Valid(id) ? Forward(factory, "orders", HttpMethod.Post, $"/orders/{id}", order, context) :
                Task.FromResult(Results.BadRequest())).RequireAuthorization("write");
await app.RunAsync();

void Client(string name, string config) => builder.Services.AddHttpClient(name, client =>
{
    var target = new Uri(Required(config));
    if (!target.IsAbsoluteUri || target.Scheme != "http")
        throw new InvalidOperationException("Configure the private lab HTTP service URL.");
    client.BaseAddress = target;
    client.Timeout = TimeSpan.FromSeconds(2);
}).ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });

static bool Valid(string id) => id.Length is >= 1 and <= 32 &&
    id.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-');

static async Task<IResult> Forward(IHttpClientFactory factory, string service, HttpMethod method,
    string path, PlaceOrder? body, HttpContext context)
{
    using var client = factory.CreateClient(service);
    using var request = new HttpRequestMessage(method, path);
    if (body is not null) request.Content = JsonContent.Create(body);
    context.Response.Headers.CacheControl = "no-store";
    try
    {
        using var response = await client.SendAsync(request, context.RequestAborted);
        if (response.StatusCode == HttpStatusCode.Accepted)
        {
            return Results.Accepted("/api" + path);
        }
        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound or HttpStatusCode.Conflict)
            return Results.StatusCode((int)response.StatusCode);
        if (response.StatusCode == HttpStatusCode.OK)
            return Results.Text(await response.Content.ReadAsStringAsync(context.RequestAborted), "application/json");
    }
    catch (HttpRequestException) { }
    catch (OperationCanceledException) when (!context.RequestAborted.IsCancellationRequested) { }
    return Results.Problem(statusCode: 503, title: "Upstream service unavailable");
}

static string Required(string name) => Environment.GetEnvironmentVariable(name) ??
    throw new InvalidOperationException("Provide the local deployment configuration.");

sealed record PlaceOrder(int Quantity, bool Decline);
sealed class TraceLine : BaseExporter<Activity>
{
    public override ExportResult Export(in Batch<Activity> batch)
    {
        foreach (var span in batch)
            Console.WriteLine($"COURSE_GATEWAY {span.Kind} {span.TraceId.ToHexString()} {span.SpanId.ToHexString()}");
        return ExportResult.Success;
    }
}
