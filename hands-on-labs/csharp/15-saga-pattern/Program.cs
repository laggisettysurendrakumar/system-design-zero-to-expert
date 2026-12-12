using Npgsql;

await using var inventory = NpgsqlDataSource.Create(Required("INVENTORY_CONNECTION"));
await using var payment = NpgsqlDataSource.Create(Required("PAYMENT_CONNECTION"));
var schema = $"saga_lab_{Guid.NewGuid():N}"; // Generated solely by the fixture.
await LabSql.Exec(inventory, $"CREATE SCHEMA {schema}");
try
{
    await LabSql.Exec(payment, $"CREATE SCHEMA {schema}");
    try
    {
        await LabSql.Exec(inventory, $"""
            CREATE TABLE {schema}.stock (sku text PRIMARY KEY, remaining int NOT NULL CHECK (remaining >= 0));
            INSERT INTO {schema}.stock VALUES ('demo', 3);
            CREATE TABLE {schema}.holds (id text PRIMARY KEY, released boolean NOT NULL DEFAULT false);
            CREATE TABLE {schema}.orders (id text PRIMARY KEY, state text NOT NULL, should_pay boolean NOT NULL);
            """);
        await LabSql.Exec(payment, $"CREATE TABLE {schema}.decisions (id text PRIMARY KEY, approved boolean NOT NULL)");

        var saga = new DemoSaga(inventory, payment, schema);
        Check(await saga.Run("ok", true) == "confirmed" && await saga.Remaining() == 2, "approved booking");
        Check(await saga.Run("declined", false) == "compensated" && await saga.Remaining() == 2, "release after decline");
        Check(await saga.Run("declined", false) == "compensated" && await saga.Remaining() == 2, "repeat release must be harmless");

        await MustInterrupt(saga.Run("recover-hold", true, "after-hold"));
        Check(await saga.State("recover-hold") == "pending" && await saga.Remaining() == 1, "hold committed before checkpoint");
        // A new orchestrator object demonstrates recovery based on durable state rather than its memory.
        saga = new DemoSaga(inventory, payment, schema);
        Check(await saga.Run("recover-hold", true) == "confirmed" && await saga.Remaining() == 1, "resuming must not decrement twice");

        await MustInterrupt(saga.Run("recover-release", false, "after-release"));
        Check(await saga.State("recover-release") == "held" && await saga.Remaining() == 1, "release committed before checkpoint");
        saga = new DemoSaga(inventory, payment, schema);
        Check(await saga.Run("recover-release", false) == "compensated" && await saga.Remaining() == 1, "resuming must not release twice");

        await MustInterrupt(saga.Run("last-unit", true, "after-payment"));
        Check(await saga.State("last-unit") == "held" && await saga.Remaining() == 0 &&
            await saga.HasPayment("last-unit"), "the payment decision committed before the checkpoint");
        saga = new DemoSaga(inventory, payment, schema);
        Check(await saga.Run("last-unit", true) == "confirmed" && await saga.Remaining() == 0,
            "resume using the recorded approval without taking stock again");
        try
        {
            await saga.Run("last-unit", false);
            throw new InvalidOperationException("Changed request should have been rejected.");
        }
        catch (ConflictingOrder) { Console.WriteLine("Existing order identity rejected changed input."); }
        Check(await saga.Run("sold-out", true) == "sold-out" && !await saga.HasPayment("sold-out"), "do not call payment without stock");
        Console.WriteLine("Saga verified: confirmation, compensation, three coordinator-recovery boundaries, idempotent stock and sold-out handling.");
    }
    finally { await LabSql.Exec(payment, $"DROP SCHEMA {schema} CASCADE"); }
}
finally { await LabSql.Exec(inventory, $"DROP SCHEMA {schema} CASCADE"); }

static async Task MustInterrupt(Task<string> step)
{
    try { await step; }
    catch (SyntheticInterruption) { return; }
    throw new InvalidOperationException("Expected the selected demo interruption.");
}
static string Required(string name) => Environment.GetEnvironmentVariable(name)
    ?? throw new InvalidOperationException("Use the disposable Compose lab.");
static void Check(bool valid, string note)
{
    if (!valid) throw new InvalidOperationException(note);
}

sealed class DemoSaga(NpgsqlDataSource inventory, NpgsqlDataSource payment, string schema)
{
    internal async Task<string> Run(string id, bool shouldPay, string? stopAfter = null)
    {
        await LabSql.Exec(inventory,
            $"INSERT INTO {schema}.orders VALUES (@id, 'pending', @pay) ON CONFLICT DO NOTHING",
            ("id", id), ("pay", shouldPay));
        if (await LabSql.Read<bool>(inventory, $"SELECT should_pay FROM {schema}.orders WHERE id=@id", ("id", id)) != shouldPay)
            throw new ConflictingOrder();

        var state = await State(id);
        if (state == "pending")
        {
            if (!await Reserve(id))
            {
                await Set(id, "sold-out");
                return "sold-out";
            }
            Interrupt(stopAfter, "after-hold");
            await Set(id, "held");
            state = "held";
        }

        if (state != "held") return state;
        await LabSql.Exec(payment,
            $"INSERT INTO {schema}.decisions VALUES (@id, @pay) ON CONFLICT DO NOTHING",
            ("id", id), ("pay", shouldPay));
        var approved = await LabSql.Read<bool>(payment, $"SELECT approved FROM {schema}.decisions WHERE id=@id", ("id", id));
        Interrupt(stopAfter, "after-payment");
        if (approved)
        {
            await Set(id, "confirmed");
            return "confirmed";
        }

        await LabSql.Exec(inventory, $"""
            WITH released AS (
                UPDATE {schema}.holds SET released=true WHERE id=@id AND NOT released RETURNING id
            )
            UPDATE {schema}.stock SET remaining=remaining+1
            WHERE sku='demo' AND EXISTS(SELECT 1 FROM released)
            """, ("id", id));
        Interrupt(stopAfter, "after-release");
        await Set(id, "compensated");
        return "compensated";
    }

    private async Task<bool> Reserve(string id)
    {
        await using var conn = await inventory.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();
        await using var insert = new NpgsqlCommand(
            $"INSERT INTO {schema}.holds(id) VALUES (@id) ON CONFLICT DO NOTHING", conn, tx);
        insert.Parameters.AddWithValue("id", id);
        if (await insert.ExecuteNonQueryAsync() == 0)
        {
            await using var current = new NpgsqlCommand($"SELECT released FROM {schema}.holds WHERE id=@id", conn, tx);
            current.Parameters.AddWithValue("id", id);
            var released = (bool)(await current.ExecuteScalarAsync() ?? throw new InvalidOperationException("Hold missing."));
            await tx.CommitAsync();
            return !released;
        }
        await using var occupy = new NpgsqlCommand(
            $"UPDATE {schema}.stock SET remaining=remaining-1 WHERE sku='demo' AND remaining>0", conn, tx);
        if (await occupy.ExecuteNonQueryAsync() != 1) return false; // Disposal rolls back the new marker.
        await tx.CommitAsync();
        return true;
    }

    internal Task<string> State(string id) =>
        LabSql.Read<string>(inventory, $"SELECT state FROM {schema}.orders WHERE id=@id", ("id", id));

    internal Task<int> Remaining() =>
        LabSql.Read<int>(inventory, $"SELECT remaining FROM {schema}.stock WHERE sku='demo'");

    internal Task<bool> HasPayment(string id) =>
        LabSql.Read<bool>(payment, $"SELECT EXISTS(SELECT 1 FROM {schema}.decisions WHERE id=@id)", ("id", id));

    private Task Set(string id, string state) =>
        LabSql.Exec(inventory, $"UPDATE {schema}.orders SET state=@state WHERE id=@id", ("id", id), ("state", state));

    private static void Interrupt(string? requested, string boundary)
    {
        if (requested == boundary) throw new SyntheticInterruption();
    }
}

static class LabSql
{
    internal static async Task Exec(NpgsqlDataSource source, string query, params (string Name, object Value)[] args)
    {
        await using var command = New(source, query, args);
        await command.ExecuteNonQueryAsync();
    }

    internal static async Task<T> Read<T>(NpgsqlDataSource source, string query, params (string Name, object Value)[] args)
    {
        await using var command = New(source, query, args);
        return (T)(await command.ExecuteScalarAsync() ?? throw new InvalidOperationException("Missing fixture result."));
    }

    private static NpgsqlCommand New(NpgsqlDataSource source, string sql, (string Name, object Value)[] args)
    {
        var command = source.CreateCommand(sql);
        foreach (var (name, value) in args) command.Parameters.AddWithValue(name, value);
        return command;
    }
}

sealed class SyntheticInterruption : Exception { }
sealed class ConflictingOrder : Exception { }
