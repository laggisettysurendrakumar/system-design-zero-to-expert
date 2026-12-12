using Npgsql;
using System.Data;

await using var db = NpgsqlDataSource.Create(Environment.GetEnvironmentVariable("PG_LAB_CONNECTION")
    ?? throw new InvalidOperationException("Run the isolated Docker Compose exercise."));
var schema = $"event_lab_{Guid.NewGuid():N}";
await Sql($"CREATE SCHEMA {schema}");
try
{
    await Sql($"""
        CREATE TABLE {schema}.streams (id text PRIMARY KEY, version integer NOT NULL);
        CREATE TABLE {schema}.events (id text NOT NULL, version integer NOT NULL, kind text NOT NULL,
            PRIMARY KEY(id, version));
        CREATE TABLE {schema}.snapshots (id text PRIMARY KEY, version integer NOT NULL, state text NOT NULL);
        INSERT INTO {schema}.streams VALUES ('B-101', 0);
        """);

    const string id = "B-101";
    var events = new BookingStore(db, schema);
    Check(await events.Append(id, 0, BookingEvent.Held), "first hold must commit");
    Check(!await events.Append(id, 0, BookingEvent.Held), "stale caller must fail");
    Check(!await events.Append(id, 1, BookingEvent.Cancelled), "invalid transition must fail before append");

    var confirmations = await Task.WhenAll(
        events.Append(id, 1, BookingEvent.Confirmed), events.Append(id, 1, BookingEvent.Confirmed));
    Check(confirmations.Count(ok => ok) == 1, "only one expected-version append can win");
    var atTwo = await events.Replay(id, useSnapshot: false);
    Check(atTwo == new BookingState(2, BookingStage.Confirmed), "authoritative event replay");
    await events.SaveSnapshot(id, atTwo);

    Check(await events.Append(id, 2, BookingEvent.Cancelled), "append cancellation");
    var full = await events.Replay(id, useSnapshot: false);
    var tail = await events.ReplayDetails(id, useSnapshot: true);
    Check(tail.SnapshotVersion == 2 && tail.TailEntries == 1, "the path must really load snapshot 2 and its one tail event");
    Check(full == tail.State && tail.State == new BookingState(3, BookingStage.Cancelled), "snapshot+tail must equal full replay");
    Check(await events.Count(id) == 3, "stale/invalid/repeated attempts must not append extra entries");
    Console.WriteLine("Event sourcing verified: guarded append, authoritative replay, and snapshot plus tail.");
}
finally { await Sql($"DROP SCHEMA {schema} CASCADE"); }

async Task Sql(string sql)
{
    await using var cmd = db.CreateCommand(sql);
    await cmd.ExecuteNonQueryAsync();
}
static void Check(bool ok, string detail)
{
    if (!ok) throw new InvalidOperationException(detail);
}

enum BookingEvent { Held, Confirmed, Cancelled }
enum BookingStage { Available, Held, Confirmed, Cancelled }
sealed record BookingState(int Version, BookingStage Stage)
{
    internal BookingState Apply(int next, BookingEvent change)
    {
        if (next != Version + 1) throw new InvalidOperationException("Gap in authoritative stream.");
        var state = (Stage, change) switch
        {
            (BookingStage.Available, BookingEvent.Held) => BookingStage.Held,
            (BookingStage.Held, BookingEvent.Confirmed) => BookingStage.Confirmed,
            (BookingStage.Confirmed, BookingEvent.Cancelled) => BookingStage.Cancelled,
            _ => throw new InvalidTransition()
        };
        return new(next, state);
    }
}
sealed class InvalidTransition : Exception { }
sealed record ReplayResult(BookingState State, int SnapshotVersion, int TailEntries);

sealed class BookingStore(NpgsqlDataSource db, string schema)
{
    internal async Task<bool> Append(string id, int expected, BookingEvent change)
    {
        var before = await Replay(id, useSnapshot: false);
        if (before.Version != expected) return false;
        try { _ = before.Apply(expected + 1, change); }
        catch (InvalidTransition) { return false; }

        await using var conn = await db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted);
        await using var advance = new NpgsqlCommand(
            $"UPDATE {schema}.streams SET version=version+1 WHERE id=@id AND version=@expected RETURNING version", conn, tx);
        advance.Parameters.AddWithValue("id", id);
        advance.Parameters.AddWithValue("expected", expected);
        if (await advance.ExecuteScalarAsync() is not int version) return false;

        await using var add = new NpgsqlCommand($"INSERT INTO {schema}.events VALUES (@id, @version, @kind)", conn, tx);
        add.Parameters.AddWithValue("id", id);
        add.Parameters.AddWithValue("version", version);
        add.Parameters.AddWithValue("kind", change.ToString());
        await add.ExecuteNonQueryAsync();
        await tx.CommitAsync();
        return true;
    }

    internal async Task<BookingState> Replay(string id, bool useSnapshot) =>
        (await ReplayDetails(id, useSnapshot)).State;

    internal async Task<ReplayResult> ReplayDetails(string id, bool useSnapshot)
    {
        var state = new BookingState(0, BookingStage.Available);
        if (useSnapshot)
        {
            await using var snapshot = db.CreateCommand($"SELECT version, state FROM {schema}.snapshots WHERE id=@id");
            snapshot.Parameters.AddWithValue("id", id);
            await using var rows = await snapshot.ExecuteReaderAsync();
            if (await rows.ReadAsync()) state = new(rows.GetInt32(0), Enum.Parse<BookingStage>(rows.GetString(1)));
        }
        var snapshotVersion = state.Version;
        var tailEntries = 0;
        await using var tail = db.CreateCommand(
            $"SELECT version, kind FROM {schema}.events WHERE id=@id AND version>@after ORDER BY version");
        tail.Parameters.AddWithValue("id", id);
        tail.Parameters.AddWithValue("after", state.Version);
        await using var changes = await tail.ExecuteReaderAsync();
        while (await changes.ReadAsync())
        {
            state = state.Apply(changes.GetInt32(0), Enum.Parse<BookingEvent>(changes.GetString(1)));
            tailEntries++;
        }
        return new(state, snapshotVersion, tailEntries);
    }

    internal async Task SaveSnapshot(string id, BookingState state)
    {
        await using var cmd = db.CreateCommand($"""
            INSERT INTO {schema}.snapshots AS snapshot VALUES (@id, @version, @state)
            ON CONFLICT(id) DO UPDATE SET version=EXCLUDED.version, state=EXCLUDED.state
            WHERE snapshot.version < EXCLUDED.version
            """);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("version", state.Version);
        cmd.Parameters.AddWithValue("state", state.Stage.ToString());
        await cmd.ExecuteNonQueryAsync();
    }

    internal async Task<long> Count(string id)
    {
        await using var cmd = db.CreateCommand($"SELECT count(*) FROM {schema}.events WHERE id=@id");
        cmd.Parameters.AddWithValue("id", id);
        return (long)(await cmd.ExecuteScalarAsync() ?? throw new InvalidOperationException("Missing count."));
    }
}
