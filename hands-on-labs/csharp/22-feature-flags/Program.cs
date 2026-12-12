using System.Globalization;
using System.Net;
using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;

if (args.Length != 1)
    throw new ArgumentException("Usage: FlagLab.dll /path/to/flags.json");
var flagFile = Path.GetFullPath(args[0]);
var builder = WebApplication.CreateBuilder(Array.Empty<string>());
builder.Configuration.AddJsonFile(flagFile, optional: false, reloadOnChange: true);
builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, 0));
builder.Services.AddFeatureManagement();

var app = builder.Build();
app.MapGet("/quote/{profile}", async (string profile, IVariantFeatureManager flags, HttpContext http) =>
{
    http.Response.Headers.CacheControl = "no-store";
    var target = profile switch
    {
        "pilot" => new TargetingContext { UserId = "pilot", Groups = ["Preview"] },
        "paused" => new TargetingContext { UserId = "paused", Groups = ["Preview"] },
        "regular" => new TargetingContext { UserId = "regular", Groups = [] },
        _ => null
    };
    if (target is null)
        return Results.NotFound();
    var enabled = await flags.IsEnabledAsync("FarePreview", target);
    var price = 750;
    return Results.Ok(new
    {
        currency = "INR",
        price,
        layout = enabled ? "preview" : "standard",
        display = enabled ? "INR " + price.ToString("0.00", CultureInfo.InvariantCulture) : null
    });
});
await app.StartAsync();
Console.WriteLine("LAB_URL " + app.Urls.Single());
await app.WaitForShutdownAsync();
