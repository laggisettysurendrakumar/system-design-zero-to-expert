using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

const string audience = "booking-lab-local";
const string issuer = "dotnet-user-jwts";
const string scope = "bookings.read";

var builder = WebApplication.CreateBuilder(args);
if (!builder.Environment.IsDevelopment())
    throw new InvalidOperationException("This training app runs only in Development with synthetic local tokens.");

// Keep the lab's HTTP listener on the loopback network.
builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(5082));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Preserve local signing keys registered by dotnet user-jwts, but fix our trust boundary.
        options.MapInboundClaims = false;
        options.IncludeErrorDetails = false;
        var checks = options.TokenValidationParameters;
        checks.RequireSignedTokens = true;
        checks.ValidateIssuerSigningKey = true;
        checks.ValidateIssuer = true;
        checks.ValidIssuer = issuer;
        checks.ValidIssuers = null;
        checks.ValidateAudience = true;
        checks.ValidAudience = audience;
        checks.ValidAudiences = null;
        checks.RequireExpirationTime = true;
        checks.ValidateLifetime = true;
        checks.ClockSkew = TimeSpan.Zero;
    });

builder.Services.AddAuthorizationBuilder().AddPolicy("ReadOwnBooking", policy =>
{
    policy.RequireAuthenticatedUser();
    policy.RequireClaim("lab_account", "alice", "bob");
    policy.RequireAssertion(context => context.User.FindAll("scope").Any(claim =>
        claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Contains(scope, StringComparer.Ordinal)));
});

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

var bookings = new Dictionary<string, Booking>(StringComparer.Ordinal)
{
    ["alice-demo"] = new("alice-demo", "alice", "A1"),
    ["bob-demo"] = new("bob-demo", "bob", "B2")
};

app.MapGet("/healthz", () => Results.Ok(new { status = "ready" }));
app.MapGet("/bookings/{id}", IResult (string id, ClaimsPrincipal user) =>
{
    // Fail closed on an ambiguous account, even if it satisfies the basic policy above.
    var accounts = user.FindAll("lab_account").ToArray();
    if (accounts.Length != 1) return Results.Forbid();

    // Hide existence when the caller does not own the resource.
    if (!bookings.TryGetValue(id, out var booking) ||
        !string.Equals(booking.Account, accounts[0].Value, StringComparison.Ordinal))
        return Results.NotFound();

    return Results.Ok(new { booking.Id, booking.Seat });
}).RequireAuthorization("ReadOwnBooking");

app.Run();

sealed record Booking(string Id, string Account, string Seat);
