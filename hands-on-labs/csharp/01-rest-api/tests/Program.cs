using System.Collections.Concurrent;

var clock = new ManualClock();
var store = new HoldStore(clock);
var first = store.Create("A1", "original");
Assert(first.Kind == Outcome.Created && first.Hold is not null, "create the first hold");
var oldId = first.Hold!.Id;
clock.Advance(TimeSpan.FromMinutes(5) - TimeSpan.FromTicks(1));
Assert(store.Find(oldId)?.Status == "held", "one tick before expiry");
Assert(store.Create("A1", "other").Kind == Outcome.Occupied, "no reclaim before expiry");
clock.Advance(TimeSpan.FromTicks(1));
Assert(store.Find(oldId)?.Status == "expired", "expiry is inclusive");
Assert(store.ListSeats().Single(x => x.SeatId == "A1").Available, "expired seat is visible");
var replacement = store.Create("A1", "replacement");
Assert(replacement.Kind == Outcome.Created && replacement.Hold?.Id != oldId, "reclaim with new key");
clock.ShiftWall(TimeSpan.FromMinutes(-20));
Assert(store.Find(oldId)?.Status == "expired", "wall-clock rollback cannot revive old hold");
Assert(store.Find(replacement.Hold!.Id)?.Status == "held", "replacement remains active");
var replay = store.Create("A1", "original");
Assert(replay.Kind == Outcome.Replay && replay.Hold?.Id == oldId && replay.Hold.Status == "expired",
    "old key replays its original expired attempt");

var results = new ConcurrentBag<CreateResult>();
Parallel.For(0, 16, _ => results.Add(store.Create("A2", "shared-key")));
Assert(results.Count(x => x.Kind == Outcome.Created) == 1 &&
    results.Count(x => x.Kind == Outcome.Replay) == 15 &&
    results.Select(x => x.Hold?.Id).Distinct().Count() == 1, "concurrent same-key replay");
Console.WriteLine("Clock boundary, reclaim, wall-clock correction, and concurrent replay checks passed.");

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class ManualClock : TimeProvider
{
    private long _ticks;
    private DateTimeOffset _utc = DateTimeOffset.UnixEpoch;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => _ticks;
    public override DateTimeOffset GetUtcNow() => _utc;
    public void Advance(TimeSpan duration) { _ticks += duration.Ticks; _utc += duration; }
    public void ShiftWall(TimeSpan offset) => _utc += offset;
}
