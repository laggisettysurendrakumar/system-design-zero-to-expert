using System.Text.Json;
using Npgsql;

var settings = Environment.GetEnvironmentVariable("PG_LAB_CONNECTION")
    ?? throw new InvalidOperationException("Run this lab with its isolated Docker Compose database.");
await using var database = NpgsqlDataSource.Create(settings);
await using var connection = await database.OpenConnectionAsync();

const string query = """
    SELECT id, booked_at
    FROM pg_temp.lab_bookings
    WHERE customer_id = @customer
    ORDER BY booked_at DESC, id DESC
    LIMIT 20
    """;

await Execute("""
    CREATE TEMP TABLE lab_bookings (id bigint NOT NULL, customer_id integer NOT NULL, booked_at timestamp NOT NULL);
    INSERT INTO pg_temp.lab_bookings
    SELECT i, (i - 1) % 1000, timestamp '2025-01-01' + i * interval '1 second'
    FROM generate_series(1, 200000) AS series(i);
    ANALYZE pg_temp.lab_bookings;
    """);

var before = await ReadRows();
var baseline = await ReadPlan();
Assert(baseline.Nodes.Any(n => n.Kind == "Seq Scan"), "baseline should scan the unindexed table");
Print("Before", baseline);

await Execute("""
    CREATE INDEX lab_bookings_customer_recent_idx
      ON pg_temp.lab_bookings (customer_id, booked_at DESC, id DESC);
    ANALYZE pg_temp.lab_bookings;
    """);
var after = await ReadRows();
var indexed = await ReadPlan();
Print("After", indexed);

var expected = Enumerable.Range(0, 20).Select(n => 199043L - n * 1000L);
Assert(before.Select(row => row.Id).SequenceEqual(expected), "fixture must return all twenty expected IDs in order");
Assert(before.SequenceEqual(after), "indexing must preserve identities, timestamps, and order");
Assert(indexed.Nodes.Any(n => n.Kind.Contains("Index", StringComparison.Ordinal)
    && n.Index == "lab_bookings_customer_recent_idx"), "planner should use our composite index");
Console.WriteLine("Verified: same 20 rows, ordered identically; matching index used.");

async Task Execute(string sql)
{
    await using var command = new NpgsqlCommand(sql, connection);
    await command.ExecuteNonQueryAsync();
}

async Task<List<(long Id, DateTime When)>> ReadRows()
{
    await using var command = new NpgsqlCommand(query, connection);
    command.Parameters.AddWithValue("customer", 42);
    await using var rows = await command.ExecuteReaderAsync();
    var result = new List<(long, DateTime)>();
    while (await rows.ReadAsync()) result.Add((rows.GetInt64(0), rows.GetDateTime(1)));
    return result;
}

async Task<Plan> ReadPlan()
{
    await using var command = new NpgsqlCommand("EXPLAIN (ANALYZE, BUFFERS, TIMING OFF, FORMAT JSON) " + query, connection);
    command.Parameters.AddWithValue("customer", 42);
    await using var reader = await command.ExecuteReaderAsync();
    if (!await reader.ReadAsync()) throw new InvalidOperationException("EXPLAIN returned no plan.");
    using var doc = JsonDocument.Parse(reader.GetString(0));
    var envelope = doc.RootElement[0];
    var root = envelope.GetProperty("Plan");
    return new Plan(Collect(root).ToArray(), envelope.GetProperty("Execution Time").GetDouble(),
        LocalBlocks(root, "Local Hit Blocks"), LocalBlocks(root, "Local Read Blocks"));
}

static long LocalBlocks(JsonElement root, string name) =>
    root.TryGetProperty(name, out var value) ? value.GetInt64() : 0;

static IEnumerable<PlanNode> Collect(JsonElement node)
{
    yield return new PlanNode(node.GetProperty("Node Type").GetString()!,
        node.TryGetProperty("Index Name", out var index) ? index.GetString() : null,
        node.TryGetProperty("Rows Removed by Filter", out var removed) ? removed.GetInt64() : null);
    if (node.TryGetProperty("Plans", out var children))
        foreach (var child in children.EnumerateArray())
            foreach (var nested in Collect(child)) yield return nested;
}

static void Print(string label, Plan plan)
{
    Console.WriteLine($"{label}: {string.Join(" -> ", plan.Nodes.Select(n => n.Index is null ? n.Kind : $"{n.Kind} ({n.Index})"))}");
    foreach (var n in plan.Nodes.Where(n => n.RowsRemoved.HasValue))
        Console.WriteLine($"  {n.Kind} removed {n.RowsRemoved} rows by filter");
    Console.WriteLine($"  Plan-root local buffers: {plan.LocalHits} hits, {plan.LocalReads} reads.");
    Console.WriteLine($"  Observed execution: {plan.Milliseconds:F3} ms (not an assertion)");
}

static void Assert(bool check, string message)
{
    if (!check) throw new InvalidOperationException(message);
}

sealed record PlanNode(string Kind, string? Index, long? RowsRemoved);
sealed record Plan(PlanNode[] Nodes, double Milliseconds, long LocalHits, long LocalReads);
