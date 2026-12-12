using System.Data;
using Npgsql;

var settings = Environment.GetEnvironmentVariable("PG_LAB_CONNECTION")
    ?? throw new InvalidOperationException("Run the isolated Docker Compose lab.");
await using var database = NpgsqlDataSource.Create(settings);
await using var setup = await database.OpenConnectionAsync();
await using var a = await database.OpenConnectionAsync();
await using var b = await database.OpenConnectionAsync();
var schema = $"isolation_lab_{Guid.NewGuid():N}"; // Generated identifier, never taken from input.
var seats = $"{schema}.seats";

await Sql(setup, $"CREATE SCHEMA {schema}");
try
{
    await Sql(setup, $"CREATE TABLE {seats} (id integer PRIMARY KEY, available boolean NOT NULL)");
    foreach (var level in new[] { IsolationLevel.ReadCommitted, IsolationLevel.RepeatableRead })
    {
        await Reset();
        await using var reader = await a.BeginTransactionAsync(level);

        var firstSeat = await Scalar<bool>(a, $"SELECT available FROM {seats} WHERE id = 1", reader);
        var firstCount = await Scalar<long>(a, $"SELECT count(*) FROM {seats} WHERE available", reader);

        await using (var writer = await b.BeginTransactionAsync())
        {
            await Sql(b, $"UPDATE {seats} SET available = false WHERE id = 1", writer);
            await Sql(b, $"INSERT INTO {seats} VALUES (3, true), (4, true)", writer);
            await writer.CommitAsync();
        }

        var secondSeat = await Scalar<bool>(a, $"SELECT available FROM {seats} WHERE id = 1", reader);
        var secondCount = await Scalar<long>(a, $"SELECT count(*) FROM {seats} WHERE available", reader);
        await reader.CommitAsync();

        Check(firstSeat && firstCount == 2, "baseline should contain two free seats");
        if (level == IsolationLevel.ReadCommitted)
            Check(!secondSeat && secondCount == 3, "Read Committed should see B's commit in later statements");
        else
            Check(secondSeat && secondCount == 2, "Repeatable Read should retain A's initial snapshot");

        Console.WriteLine($"{level}: seat 1 {firstSeat}->{secondSeat}; available count {firstCount}->{secondCount}");
    }

    await Reset();
    await using (var first = await a.BeginTransactionAsync(IsolationLevel.RepeatableRead))
    await using (var second = await b.BeginTransactionAsync(IsolationLevel.RepeatableRead))
    {
        Check(await Scalar<long>(a, $"SELECT count(*) FROM {seats} WHERE available", first) == 2, "Repeatable Read: A sees two seats");
        Check(await Scalar<long>(b, $"SELECT count(*) FROM {seats} WHERE available", second) == 2, "Repeatable Read: B sees two seats");
        await Sql(a, $"UPDATE {seats} SET available = false WHERE id = 1", first);
        await first.CommitAsync();
        await Sql(b, $"UPDATE {seats} SET available = false WHERE id = 2", second);
        await second.CommitAsync();
    }
    Check(await Scalar<long>(setup, $"SELECT count(*) FROM {seats} WHERE available") == 0,
        "Repeatable Read example should demonstrate write skew");
    Console.WriteLine("Repeatable Read write skew: both committed; zero seats remain.");

    await Reset();
    await using (var first = await a.BeginTransactionAsync(IsolationLevel.Serializable))
    await using (var second = await b.BeginTransactionAsync(IsolationLevel.Serializable))
    {
        Check(await Scalar<long>(a, $"SELECT count(*) FROM {seats} WHERE available", first) == 2, "A sees two seats");
        Check(await Scalar<long>(b, $"SELECT count(*) FROM {seats} WHERE available", second) == 2, "B sees two seats");
        // Both would independently sell one distinct seat while trying to leave at least one free.
        await Sql(a, $"UPDATE {seats} SET available = false WHERE id = 1", first);
        await first.CommitAsync();

        var aborted = false;
        try
        {
            await Sql(b, $"UPDATE {seats} SET available = false WHERE id = 2", second);
            await second.CommitAsync();
        }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.SerializationFailure)
        {
            aborted = true;
            Console.WriteLine($"Serializable: PostgreSQL rejected an unsafe overlapping decision ({error.SqlState}).");
        }
        Check(aborted, "Serializable must reject the incompatible combined result");
    }

    Check(await Scalar<long>(setup, $"SELECT count(*) FROM {seats} WHERE available") == 1,
        "final committed state must leave one seat available");
    Console.WriteLine("Transaction isolation checks passed.");
}
finally
{
    await Sql(setup, $"DROP SCHEMA {schema} CASCADE");
}

async Task Reset()
{
    await Sql(setup, $"TRUNCATE {seats}; INSERT INTO {seats} VALUES (1, true), (2, true)");
}

static async Task Sql(NpgsqlConnection c, string text, NpgsqlTransaction? transaction = null)
{
    await using var cmd = new NpgsqlCommand(text, c, transaction);
    await cmd.ExecuteNonQueryAsync();
}

static async Task<T> Scalar<T>(NpgsqlConnection c, string text, NpgsqlTransaction? transaction = null)
{
    await using var cmd = new NpgsqlCommand(text, c, transaction);
    return (T)(await cmd.ExecuteScalarAsync() ?? throw new InvalidOperationException("No scalar result."));
}

static void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
