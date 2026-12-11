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
record Hold(Guid Id, string SeatId, DateTimeOffset ExpiresAt, string Status);
enum Outcome { Created, Replay, UnknownSeat, KeyConflict, Occupied }
record CreateResult(Outcome Kind, Hold? Hold = null);

sealed class HoldStore(TimeProvider clock)
{
    private readonly object _gate = new();
    private readonly string[] _seats = ["A1", "A2", "A3"];
    private readonly Dictionary<Guid, Hold> _holds = new();
    private readonly Dictionary<string, Guid> _byAttempt = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Guid> _activeBySeat = new(StringComparer.Ordinal);

    public CreateResult Create(string seatId, string key)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            if (_byAttempt.TryGetValue(key, out var prior))
            {
                var previous = _holds[prior];
                return previous.SeatId == seatId
                    ? new(Outcome.Replay, At(previous, now))
                    : new(Outcome.KeyConflict);
            }

            if (Array.IndexOf(_seats, seatId) < 0)
                return new(Outcome.UnknownSeat);

            if (_activeBySeat.TryGetValue(seatId, out var active) && _holds[active].ExpiresAt > now)
                return new(Outcome.Occupied);

            var hold = new Hold(Guid.NewGuid(), seatId, now.AddMinutes(5), "held");
            _holds.Add(hold.Id, hold);
            _byAttempt.Add(key, hold.Id);
            _activeBySeat[seatId] = hold.Id;
            return new(Outcome.Created, hold);
        }
    }

    public Hold? Find(Guid id)
    {
        lock (_gate)
            return _holds.TryGetValue(id, out var hold) ? At(hold, clock.GetUtcNow()) : null;
    }

    public IReadOnlyList<SeatAvailability> ListSeats()
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            return _seats.Select(seat => new SeatAvailability(
                seat, !_activeBySeat.TryGetValue(seat, out var hold) || _holds[hold].ExpiresAt <= now
            )).ToArray();
        }
    }

    private static Hold At(Hold hold, DateTimeOffset now) =>
        hold.ExpiresAt > now ? hold : hold with { Status = "expired" };
}

record SeatAvailability(string SeatId, bool Available);
