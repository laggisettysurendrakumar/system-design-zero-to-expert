using System.Diagnostics;
using Npgsql;

var mode = args.SingleOrDefault() ?? throw new ArgumentException("Use initial, while-offline or catch-up.");
await using var primarySource = NpgsqlDataSource.Create(Required("PRIMARY_CONNECTION"));
await using var primary = await primarySource.OpenConnectionAsync();
Check(!await InRecovery(primary), "primary should accept writes");
if (mode == "while-offline")
{
    await Insert(primary, "while-standby-offline");
    Check(await Exists(primary, "while-standby-offline"), "primary must commit independently");
    Console.WriteLine("Primary committed a marker while standby was stopped.");
    return;
}

if (mode is not ("initial" or "catch-up")) throw new ArgumentException("Unknown exercise phase.");
await using var standbySource = NpgsqlDataSource.Create(Required("STANDBY_CONNECTION"));
await using var standby = await standbySource.OpenConnectionAsync();
Check(await InRecovery(standby), "standby must be in recovery");
if (mode == "initial")
{
    await Insert(primary, "initial-primary-write");
    await AwaitMarker(standby, "initial-primary-write");
    var rejected = false;
    try { await Insert(standby, "must-not-commit"); }
    catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.ReadOnlySqlTransaction)
    {
        rejected = true;
        Console.WriteLine($"Standby denied a write ({error.SqlState}).");
    }
    Check(rejected && !await Exists(primary, "must-not-commit"), "standby write must not commit");
}
else
{
    await AwaitMarker(standby, "while-standby-offline");
    Console.WriteLine("Restarted standby caught up with the marker committed during its outage.");
}

static string Required(string key) => Environment.GetEnvironmentVariable(key)
    ?? throw new InvalidOperationException("Run using the isolated Compose lab.");

static async Task<bool> InRecovery(NpgsqlConnection c)
{
    await using var cmd = new NpgsqlCommand("SELECT pg_is_in_recovery()", c);
    return (bool)(await cmd.ExecuteScalarAsync() ?? throw new InvalidOperationException("No role state."));
}

static async Task Insert(NpgsqlConnection c, string id)
{
    await using var cmd = new NpgsqlCommand("INSERT INTO public.markers(id) VALUES (@id) ON CONFLICT DO NOTHING", c);
    cmd.Parameters.AddWithValue("id", id);
    await cmd.ExecuteNonQueryAsync();
}

static async Task<bool> Exists(NpgsqlConnection c, string id, CancellationToken cancellationToken = default)
{
    await using var cmd = new NpgsqlCommand("SELECT EXISTS (SELECT 1 FROM public.markers WHERE id = @id)", c);
    cmd.Parameters.AddWithValue("id", id);
    return (bool)(await cmd.ExecuteScalarAsync(cancellationToken) ?? throw new InvalidOperationException("No marker lookup."));
}

static async Task AwaitMarker(NpgsqlConnection standby, string id)
{
    var elapsed = Stopwatch.StartNew();
    using var budget = new CancellationTokenSource(TimeSpan.FromSeconds(15));
    try
    {
        while (true)
        {
            if (await Exists(standby, id, budget.Token))
            {
                Console.WriteLine($"Standby observed {id} after {elapsed.ElapsedMilliseconds} ms of polling.");
                return;
            }
            await Task.Delay(100, budget.Token);
        }
    }
    catch (OperationCanceledException error) when (budget.IsCancellationRequested)
    {
        throw new TimeoutException($"Standby did not observe {id} in the lab's polling budget.", error);
    }
}

static void Check(bool condition, string explanation)
{
    if (!condition) throw new InvalidOperationException(explanation);
}
