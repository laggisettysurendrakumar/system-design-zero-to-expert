record Hold(Guid Id, string SeatId, DateTimeOffset ExpiresAt, string Status);
enum Outcome { Created, Replay, UnknownSeat, KeyConflict, Occupied }
record CreateResult(Outcome Kind, Hold? Hold = null);

sealed class HoldStore(TimeProvider clock)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);
    private readonly object _gate = new();
    private readonly string[] _seats = ["A1", "A2", "A3"];
    private readonly Dictionary<Guid, StoredHold> _holds = new();
    private readonly Dictionary<string, Guid> _byAttempt = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Guid> _activeBySeat = new(StringComparer.Ordinal);

    public CreateResult Create(string seatId, string key)
    {
        lock (_gate)
        {
            var now = clock.GetTimestamp();
            if (_byAttempt.TryGetValue(key, out var prior))
            {
                var previous = _holds[prior];
                return previous.Value.SeatId == seatId
                    ? new(Outcome.Replay, At(previous, now))
                    : new(Outcome.KeyConflict);
            }

            if (Array.IndexOf(_seats, seatId) < 0)
                return new(Outcome.UnknownSeat);

            if (_activeBySeat.TryGetValue(seatId, out var active) && IsActive(_holds[active], now))
                return new(Outcome.Occupied);

            var hold = new Hold(Guid.NewGuid(), seatId, clock.GetUtcNow() + Lifetime, "held");
            _holds.Add(hold.Id, new StoredHold(hold, now));
            _byAttempt.Add(key, hold.Id);
            _activeBySeat[seatId] = hold.Id;
            return new(Outcome.Created, hold);
        }
    }

    public Hold? Find(Guid id)
    {
        lock (_gate)
            return _holds.TryGetValue(id, out var hold) ? At(hold, clock.GetTimestamp()) : null;
    }

    public IReadOnlyList<SeatAvailability> ListSeats()
    {
        lock (_gate)
        {
            var now = clock.GetTimestamp();
            return _seats.Select(seat => new SeatAvailability(
                seat, !_activeBySeat.TryGetValue(seat, out var hold) || !IsActive(_holds[hold], now)
            )).ToArray();
        }
    }

    private bool IsActive(StoredHold hold, long now) =>
        _activeBySeat.TryGetValue(hold.Value.SeatId, out var active) &&
        active == hold.Value.Id && clock.GetElapsedTime(hold.StartedAt, now) < Lifetime;

    private Hold At(StoredHold hold, long now) =>
        IsActive(hold, now) ? hold.Value : hold.Value with { Status = "expired" };

    private sealed record StoredHold(Hold Value, long StartedAt);
}

record SeatAvailability(string SeatId, bool Available);
