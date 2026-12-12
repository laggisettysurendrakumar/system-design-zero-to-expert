using System.Diagnostics;
using System.Text.Json;
using Npgsql;

sealed record Envelope(Guid Id, string Kind, string OrderId, int Quantity, bool Decline, string? Trace);
sealed record Pending(long Sequence, string Destination, string Body);
sealed class Store(NpgsqlDataSource source, string role)
{
    private const string Common = """
        CREATE TABLE IF NOT EXISTS inbox (event_id uuid PRIMARY KEY);
        CREATE TABLE IF NOT EXISTS outbox (
            seq bigserial PRIMARY KEY, destination text NOT NULL, body text NOT NULL, sent boolean NOT NULL DEFAULT false);
        """;
    public async Task Initialize(CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        await Exec(db, null, ct, Common + (role switch
        {
            "orders" => """
                CREATE TABLE IF NOT EXISTS orders (
                    id text PRIMARY KEY, quantity integer NOT NULL, decline boolean NOT NULL, status text NOT NULL);
                """,
            "inventory" => """
                CREATE TABLE IF NOT EXISTS stock (sku text PRIMARY KEY, name text NOT NULL, available integer NOT NULL CHECK (available >= 0));
                INSERT INTO stock VALUES ('train','Weekend train',10) ON CONFLICT DO NOTHING;
                CREATE TABLE IF NOT EXISTS holds (id text PRIMARY KEY, quantity integer NOT NULL, state text NOT NULL);
                """,
            _ => """
                CREATE TABLE IF NOT EXISTS payments (id text PRIMARY KEY, declined boolean NOT NULL);
                """
        }));
    }

    public async Task<bool> Create(string id, OrderInput body, CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        await using var tx = await db.BeginTransactionAsync(ct);
        if (await Exec(db, tx, ct, "INSERT INTO orders VALUES ($1,$2,$3,'RESERVING') ON CONFLICT DO NOTHING",
                       id, body.Quantity, body.Decline) == 0)
        {
            var same = (bool)(await Scalar(db, tx, ct,
                "SELECT quantity=$2 AND decline=$3 FROM orders WHERE id=$1", id, body.Quantity, body.Decline) ?? false);
            await tx.CommitAsync(ct);
            return same;
        }
        await Emit(db, tx, ct, "inventory", new(Guid.NewGuid(), "Reserve", id, body.Quantity, body.Decline, Activity.Current?.Id));
        await tx.CommitAsync(ct);
        return true;
    }

    public async Task<bool> Apply(Envelope e, CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        await using var tx = await db.BeginTransactionAsync(ct);
        if (await Exec(db, tx, ct, "INSERT INTO inbox VALUES ($1) ON CONFLICT DO NOTHING", e.Id) == 0)
        {
            await tx.CommitAsync(ct);
            return false;
        }
        switch ((role, e.Kind))
        {
            case ("inventory", "Reserve"):
                if (await Exec(db, tx, ct, "INSERT INTO holds VALUES ($1,$2,'PENDING') ON CONFLICT DO NOTHING", e.OrderId, e.Quantity) != 1)
                    break;
                var reserved = await Exec(db, tx, ct,
                    "UPDATE stock SET available=available-$1 WHERE sku='train' AND available >= $1", e.Quantity) == 1;
                await Exec(db, tx, ct, "UPDATE holds SET state=$2 WHERE id=$1", e.OrderId, reserved ? "HELD" : "UNAVAILABLE");
                await Next("orders", reserved ? "Reserved" : "Unavailable");
                break;
            case ("inventory", "Release"):
            case ("inventory", "Commit"):
                var release = e.Kind == "Release";
                var actual = await Scalar(db, tx, ct,
                    "UPDATE holds SET state=$2 WHERE id=$1 AND state='HELD' RETURNING quantity",
                    e.OrderId, release ? "RELEASED" : "COMMITTED");
                if (actual is int quantity)
                {
                    if (release) await Exec(db, tx, ct, "UPDATE stock SET available=available+$1 WHERE sku='train'", quantity);
                    await Next("orders", release ? "Released" : "Committed");
                }
                break;
            case ("payments", "Pay"):
                if (await Exec(db, tx, ct, "INSERT INTO payments VALUES ($1,$2) ON CONFLICT DO NOTHING",
                               e.OrderId, e.Decline) == 1)
                    await Next("orders", e.Decline ? "Declined" : "Authorized");
                break;
            case ("orders", "Reserved"):
                if (await Move("RESERVING", "PAYING")) await Next("payments", "Pay");
                break;
            case ("orders", "Unavailable"):
                await Move("RESERVING", "OUT_OF_STOCK");
                break;
            case ("orders", "Declined"):
                if (await Move("PAYING", "RELEASING")) await Next("inventory", "Release");
                break;
            case ("orders", "Authorized"):
                if (await Move("PAYING", "FINALIZING")) await Next("inventory", "Commit");
                break;
            case ("orders", "Released"):
                await Move("RELEASING", "CANCELLED");
                break;
            case ("orders", "Committed"):
                await Move("FINALIZING", "CONFIRMED");
                break;
            default:
                throw new InvalidOperationException("Message not valid for this service.");
        }
        await tx.CommitAsync(ct);
        return true;

        async Task<bool> Move(string before, string after) =>
            await Exec(db, tx, ct, "UPDATE orders SET status=$3 WHERE id=$1 AND status=$2", e.OrderId, before, after) == 1;
        Task Next(string destination, string type) => Emit(db, tx, ct, destination,
            e with { Id = Guid.NewGuid(), Kind = type, Trace = Activity.Current?.Id });
    }

    public async Task<Pending?> ReadPending(CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        await using var c = Bind(db, null, "SELECT seq,destination,body FROM outbox WHERE NOT sent ORDER BY seq LIMIT 1");
        await using var reader = await c.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? new(reader.GetInt64(0), reader.GetString(1), reader.GetString(2)) : null;
    }

    public async Task MarkSent(long seq, CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        await Exec(db, null, ct, "UPDATE outbox SET sent=true WHERE seq=$1", seq);
    }

    public async Task<int> Available(CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        return (int)(await Scalar(db, null, ct, "SELECT available FROM stock WHERE sku='train'")! ?? 0);
    }

    public async Task<string> ProductName(CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        return (string)(await Scalar(db, null, ct, "SELECT name FROM stock WHERE sku='train'") ?? "unknown");
    }

    public async Task<string?> OrderStatus(string id, CancellationToken ct)
    {
        await using var db = await source.OpenConnectionAsync(ct);
        return await Scalar(db, null, ct, "SELECT status FROM orders WHERE id=$1", id) as string;
    }

    private static Task Emit(NpgsqlConnection db, NpgsqlTransaction tx, CancellationToken ct, string destination, Envelope e) =>
        Exec(db, tx, ct, "INSERT INTO outbox(destination,body) VALUES ($1,$2)", destination, JsonSerializer.Serialize(e));

    private static NpgsqlCommand Bind(NpgsqlConnection db, NpgsqlTransaction? tx, string sql, params object[] values)
    {
        var command = new NpgsqlCommand(sql, db, tx);
        foreach (var value in values) command.Parameters.Add(new NpgsqlParameter { Value = value });
        return command;
    }

    private static async Task<int> Exec(NpgsqlConnection db, NpgsqlTransaction? tx, CancellationToken ct, string sql, params object[] values)
    {
        await using var command = Bind(db, tx, sql, values);
        return await command.ExecuteNonQueryAsync(ct);
    }

    private static async Task<object?> Scalar(NpgsqlConnection db, NpgsqlTransaction? tx, CancellationToken ct, string sql, params object[] values)
    {
        await using var command = Bind(db, tx, sql, values);
        return await command.ExecuteScalarAsync(ct);
    }
}
