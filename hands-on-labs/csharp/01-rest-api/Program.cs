using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddSingleton<HoldStore>();
var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { status = "ready" }));
app.MapGet("/seats", (HoldStore store) => Results.Ok(store.ListSeats()));
app.MapGet("/holds/{id:guid}", IResult (Guid id, HoldStore store) =>
    store.Find(id) is { } hold ? Results.Ok(hold) : Results.NotFound());

app.MapPost("/holds", IResult (
    [FromBody] CreateHold request,
    [FromHeader(Name = "Idempotency-Key")] string? key,
    HoldStore store) =>
{
    var seat = request.SeatId?.Trim().ToUpperInvariant();
    if (seat is null || seat.Length is < 1 or > 12)
        return Results.BadRequest(new { error = "A seat ID is required." });
    if (string.IsNullOrWhiteSpace(key) || key.Length > 80 ||
        key.Any(ch => !(char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_' or '.')))
        return Results.BadRequest(new { error = "Provide a 1–80 character Idempotency-Key using letters, digits, dot, dash, or underscore." });

    var result = store.Create(seat, key);
    return result.Kind switch
    {
        Outcome.Created => Results.Created($"/holds/{result.Hold!.Id}", result.Hold),
        Outcome.Replay => Results.Ok(result.Hold),
        Outcome.UnknownSeat => Results.NotFound(new { error = "Seat not found." }),
        Outcome.KeyConflict => Results.Conflict(new { error = "This key is already bound to a different seat." }),
        _ => Results.Conflict(new { error = "Seat is currently held." })
    };
});

app.Run();

record CreateHold(string? SeatId);
