using System.Text;
using System.Text.Json;
using Npgsql;
using RabbitMQ.Client;

var suffix = Guid.NewGuid().ToString("N");
var schema = $"outbox_lab_{suffix}"; // Generated identifier, never user input.
var queue = $"course.outbox.{suffix}";
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(45));
var token = deadline.Token;

await using var dataSource = NpgsqlDataSource.Create(Required("PG_LAB_CONNECTION"));
await using var db = await dataSource.OpenConnectionAsync(token);
await Execute($"CREATE SCHEMA {schema}");
try
{
    await Execute($"""
        CREATE TABLE {schema}.bookings (id text PRIMARY KEY);
        CREATE TABLE {schema}.outbox
            (id text PRIMARY KEY, payload jsonb NOT NULL, sent_at timestamptz);
        CREATE TABLE {schema}.receipt_effects (event_id text PRIMARY KEY, booking_id text NOT NULL);
        """);
    var failureObserved = false;
    try { await Book("booking-rolled-back", "event-rolled-back", injectBeforeCommit: true); }
    catch (SyntheticFailure) { failureObserved = true; }
    Check(failureObserved &&
          await Count("bookings") == 0 &&
          await Count("outbox") == 0, "rollback must leave neither booking nor event");

    await Book("booking-101", "event-101");
    Check(await Count("bookings") == 1 && await Count("outbox", "WHERE sent_at IS NULL") == 1,
        "commit must persist both booking and unsent event");

    var factory = new ConnectionFactory
    {
        HostName = Required("RABBIT_HOST"), UserName = Required("RABBIT_USER"),
        Password = Required("RABBIT_PASSWORD"), AutomaticRecoveryEnabled = false
    };
    await using var conn = await factory.CreateConnectionAsync(token);
    await using var channel = await conn.CreateChannelAsync(
        new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), token);
    await channel.QueueDeclareAsync(queue, true, false, false, null, cancellationToken: token);

    failureObserved = false;
    try { await Relay(failAfterConfirm: true); }
    catch (SyntheticFailure) { failureObserved = true; }
    Check(failureObserved && await Count("outbox", "WHERE sent_at IS NULL") == 1,
        "publish confirmation did not record a successful relay checkpoint");
    Check(await Relay() && !await Relay(), "relay should retry once and then have no unsent record");

    var handled = new List<int>();
    for (var i = 0; i < 2; i++)
    {
        var delivery = await channel.BasicGetAsync(queue, autoAck: false, cancellationToken: token)
            ?? throw new InvalidOperationException("Expected both broker publications.");
        var item = JsonSerializer.Deserialize<BookingConfirmed>(delivery.Body.Span)
            ?? throw new InvalidOperationException("Missing synthetic payload.");
        Check(delivery.BasicProperties.MessageId == "event-101" && item.EventId == "event-101" &&
              item.BookingId == "booking-101", "both publications should have the same stable identity");
        await using var record = new NpgsqlCommand($"""
            INSERT INTO {schema}.receipt_effects VALUES (@event, @booking)
            ON CONFLICT (event_id) DO NOTHING
            """, db);
        record.Parameters.AddWithValue("event", item.EventId);
        record.Parameters.AddWithValue("booking", item.BookingId);
        handled.Add(await record.ExecuteNonQueryAsync(token));
        await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, cancellationToken: token);
    }
    Check(handled.SequenceEqual(new[] { 1, 0 }) && await Count("receipt_effects") == 1,
        "the duplicate publication must not duplicate the stored effect");
    await channel.CloseAsync(cancellationToken: token);
    await using var verifier = await conn.CreateChannelAsync(cancellationToken: token);
    Check(await verifier.BasicGetAsync(queue, autoAck: false, cancellationToken: token) is null,
        "acknowledged publications must remain gone when the first channel closes");

    Console.WriteLine("Outbox verified: rollback, durable pending event, confirmed publish, and duplicate replay with one effect.");

    async Task<bool> Relay(bool failAfterConfirm = false)
    {
        string eventId, payload;
        await using (var pending = new NpgsqlCommand($"""
            SELECT id, payload FROM {schema}.outbox WHERE sent_at IS NULL ORDER BY id LIMIT 1
            """, db))
        await using (var rows = await pending.ExecuteReaderAsync(token))
        {
            if (!await rows.ReadAsync(token)) return false;
            eventId = rows.GetString(0);
            payload = rows.GetString(1);
        }

        await channel.BasicPublishAsync("", queue, mandatory: true,
            new BasicProperties { MessageId = eventId, ContentType = "application/json", Persistent = true },
            Encoding.UTF8.GetBytes(payload), token);
        if (failAfterConfirm) throw new SyntheticFailure();

        await using var mark = new NpgsqlCommand(
            $"UPDATE {schema}.outbox SET sent_at = now() WHERE id = @id AND sent_at IS NULL", db);
        mark.Parameters.AddWithValue("id", eventId);
        Check(await mark.ExecuteNonQueryAsync(token) == 1, "single relay should mark one row as sent");
        return true;
    }
}
finally { await Execute($"DROP SCHEMA {schema} CASCADE"); }

async Task Book(string bookingId, string eventId, bool injectBeforeCommit = false)
{
    await using var tx = await db.BeginTransactionAsync(token);
    await using var booking = new NpgsqlCommand($"INSERT INTO {schema}.bookings VALUES (@id)", db, tx);
    booking.Parameters.AddWithValue("id", bookingId);
    await booking.ExecuteNonQueryAsync(token);

    await using var record = new NpgsqlCommand(
        $"INSERT INTO {schema}.outbox(id,payload) VALUES (@id,CAST(@body AS jsonb))", db, tx);
    record.Parameters.AddWithValue("id", eventId);
    record.Parameters.AddWithValue("body", JsonSerializer.Serialize(new BookingConfirmed(eventId, bookingId)));
    await record.ExecuteNonQueryAsync(token);
    if (injectBeforeCommit) throw new SyntheticFailure();
    await tx.CommitAsync(token);
}

async Task<long> Count(string name, string filter = "")
{
    // Both arguments are constants controlled by this teaching program.
    await using var command = new NpgsqlCommand($"SELECT count(*) FROM {schema}.{name} {filter}", db);
    return (long)(await command.ExecuteScalarAsync(token) ?? throw new InvalidOperationException("Missing count."));
}

async Task Execute(string sql)
{
    await using var cmd = new NpgsqlCommand(sql, db);
    await cmd.ExecuteNonQueryAsync();
}

static string Required(string name) => Environment.GetEnvironmentVariable(name)
    ?? throw new InvalidOperationException("Run using the isolated Compose lab.");
static void Check(bool valid, string note)
{
    if (!valid) throw new InvalidOperationException(note);
}
sealed record BookingConfirmed(string EventId, string BookingId);
sealed class SyntheticFailure : Exception { }
