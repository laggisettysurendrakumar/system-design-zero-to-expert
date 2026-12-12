using Npgsql;

await using var db = NpgsqlDataSource.Create(Environment.GetEnvironmentVariable("PG_LAB_CONNECTION")
    ?? throw new InvalidOperationException("Run via the private Compose lab."));
var s = $"cqrs_lab_{Guid.NewGuid():N}";
await Execute($"CREATE SCHEMA {s}");
try
{
    await Execute($"""
        CREATE TABLE {s}.seats (id text PRIMARY KEY, available boolean NOT NULL, version integer NOT NULL);
        CREATE TABLE {s}.changes (seat_id text NOT NULL, version integer NOT NULL,
            available boolean NOT NULL, PRIMARY KEY (seat_id, version));
        CREATE TABLE {s}.seat_map (seat_id text PRIMARY KEY, available boolean NOT NULL, version integer NOT NULL);
        INSERT INTO {s}.seats VALUES ('A1', true, 0), ('A2', true, 0);
        INSERT INTO {s}.seat_map VALUES ('A1', true, 0), ('A2', true, 0);
        """);

    var commands = new BookingCommands(db, s);
    var queries = new SeatQueries(db, s);
    var projection = new Projection(db, s);
    Check(await queries.Get("A1") == new SeatCard("A1", true, 0), "initial read model");

    var accepted = await commands.Hold("A1", expectedVersion: 0);
    Check(accepted == 1, "first authoritative hold should succeed");
    Check(await queries.Get("A1") == new SeatCard("A1", true, 0), "projection may still show cached availability");
    Check(await commands.Hold("A1", expectedVersion: 0) is null, "stale version must not create a second hold");
    Check(await commands.Hold("A1", expectedVersion: 1) is null, "correct version must not override unavailable seat");
    Console.WriteLine("Command version 1 committed while query still showed version 0.");

    var changes = await projection.ReadChanges();
    Check(changes.Count == 1 && changes[0] == new SeatCard("A1", false, 1), "one result event from write model");
    Check(await projection.Apply(changes[0]), "fresh projection must apply");
    Check(!await projection.Apply(changes[0]), "duplicate version must not update projection");
    Check(!await projection.Apply(new SeatCard("A1", true, 0)), "old data must not win");
    Check(await queries.Get("A1") == new SeatCard("A1", false, 1), "projected view caught up");
    var interrupted = false;
    try { await commands.Hold("A2", expectedVersion: 0, interruptAfterUpdate: true); }
    catch (SyntheticRollback) { interrupted = true; }
    Check(interrupted && (await projection.ReadChanges()).Count == 1,
        "interrupted authoritative update must not create a change");
    Check(await commands.Hold("A2", expectedVersion: 0) == 1,
        "the original version must still be writable after rollback");
    Console.WriteLine("CQRS checks passed: independent models, synthetic lag, guarded write, rollback, and versioned projection.");
}
finally { await Execute($"DROP SCHEMA {s} CASCADE"); }

async Task Execute(string sql)
{
    await using var cmd = db.CreateCommand(sql);
    await cmd.ExecuteNonQueryAsync();
}

static void Check(bool good, string note)
{
    if (!good) throw new InvalidOperationException(note);
}

sealed record SeatCard(string Id, bool Available, int Version);

sealed class BookingCommands(NpgsqlDataSource db, string schema)
{
    internal async Task<int?> Hold(string seat, int expectedVersion, bool interruptAfterUpdate = false)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();
        await using var change = new NpgsqlCommand($"""
            UPDATE {schema}.seats SET available=false, version=version+1
            WHERE id=@seat AND available AND version=@expected
            RETURNING version
            """, conn, tx);
        change.Parameters.AddWithValue("seat", seat);
        change.Parameters.AddWithValue("expected", expectedVersion);
        if (await change.ExecuteScalarAsync() is not int version) return null;

        if (interruptAfterUpdate) throw new SyntheticRollback();

        await using var eventCmd = new NpgsqlCommand(
            $"INSERT INTO {schema}.changes VALUES (@seat, @version, false)", conn, tx);
        eventCmd.Parameters.AddWithValue("seat", seat);
        eventCmd.Parameters.AddWithValue("version", version);
        await eventCmd.ExecuteNonQueryAsync();
        await tx.CommitAsync();
        return version;
    }
}

sealed class SeatQueries(NpgsqlDataSource db, string schema)
{
    internal async Task<SeatCard?> Get(string id)
    {
        await using var cmd = db.CreateCommand($"SELECT seat_id, available, version FROM {schema}.seat_map WHERE seat_id=@id");
        cmd.Parameters.AddWithValue("id", id);
        await using var rows = await cmd.ExecuteReaderAsync();
        return await rows.ReadAsync() ? new(rows.GetString(0), rows.GetBoolean(1), rows.GetInt32(2)) : null;
    }
}

sealed class Projection(NpgsqlDataSource db, string schema)
{
    internal async Task<List<SeatCard>> ReadChanges()
    {
        await using var cmd = db.CreateCommand($"SELECT seat_id, available, version FROM {schema}.changes ORDER BY seat_id, version");
        await using var rows = await cmd.ExecuteReaderAsync();
        var output = new List<SeatCard>();
        while (await rows.ReadAsync()) output.Add(new(rows.GetString(0), rows.GetBoolean(1), rows.GetInt32(2)));
        return output;
    }

    internal async Task<bool> Apply(SeatCard card)
    {
        await using var cmd = db.CreateCommand($"""
            INSERT INTO {schema}.seat_map AS projection VALUES (@id, @available, @version)
            ON CONFLICT(seat_id) DO UPDATE SET available=EXCLUDED.available, version=EXCLUDED.version
            WHERE projection.version < EXCLUDED.version
            """);
        cmd.Parameters.AddWithValue("id", card.Id);
        cmd.Parameters.AddWithValue("available", card.Available);
        cmd.Parameters.AddWithValue("version", card.Version);
        return await cmd.ExecuteNonQueryAsync() == 1;
    }
}

sealed class SyntheticRollback : Exception { }
