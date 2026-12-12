using System.Data;
using System.Text.Json;
using Npgsql;
using RabbitMQ.Client;

var suffix = Guid.NewGuid().ToString("N");
var schema = $"consumer_lab_{suffix}";
var queue = $"course.idempotent.{suffix}";
using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(45));
var token = deadline.Token;
await using var db = NpgsqlDataSource.Create(Required("PG_LAB_CONNECTION"));
await using var setup = await db.OpenConnectionAsync(token);
await Sql($"CREATE SCHEMA {schema}");

try
{
    await Sql($"""
        CREATE TABLE {schema}.processed (event_id text PRIMARY KEY, account_id text NOT NULL, points integer NOT NULL);
        CREATE TABLE {schema}.balances (account_id text PRIMARY KEY, points integer NOT NULL);
        """);
    var factory = new ConnectionFactory
    {
        HostName = Required("RABBIT_HOST"), UserName = Required("RABBIT_USER"),
        Password = Required("RABBIT_PASSWORD"), AutomaticRecoveryEnabled = false
    };
    await using var conn = await factory.CreateConnectionAsync(token);
    await using var channel = await conn.CreateChannelAsync(new CreateChannelOptions(
        publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), token);
    await channel.QueueDeclareAsync(queue, true, false, false, null, cancellationToken: token);

    const string account = "synthetic-account";
    var firstAward = new Award("event-a", account, 10);
    await channel.BasicPublishAsync("", queue, mandatory: true,
        new BasicProperties { MessageId = firstAward.Id, ContentType = "application/json", Persistent = true },
        JsonSerializer.SerializeToUtf8Bytes(firstAward), token);
    var first = await Receive();
    Check(await Apply(first.Award), "first delivery did not apply");
    // Deliberately recreate post-commit/pre-ack state without killing the lab process.
    await channel.BasicNackAsync(first.Tag, multiple: false, requeue: true, cancellationToken: token);
    var again = await Receive();
    Check(again.Redelivered && again.Award == first.Award, "expected actual RabbitMQ redelivery");
    Check(!await Apply(again.Award), "redelivery must not add another effect");
    await channel.BasicAckAsync(again.Tag, multiple: false, cancellationToken: token);
    Check(await Points(account) == 10, "redelivery changed the balance");

    var same = new Award("event-b", account, 20);
    var both = await Task.WhenAll(Apply(same), Apply(same));
    Check(both.Count(x => x) == 1 && await Points(account) == 30, "overlapping attempts must apply once");

    var aborted = new Award("event-c", account, 7);
    try { await Apply(aborted, failAfterClaim: true); }
    catch (SyntheticFailure) { Console.WriteLine("Injected failure after dedup marker insertion."); }
    Check(await Points(account) == 30, "failed transaction affected balance");
    Check(await Apply(aborted) && await Points(account) == 37, "retry must succeed after marker rollback");

    var afterEffect = new Award("event-d", account, 11);
    var afterEffectFailed = false;
    try { await Apply(afterEffect, failBeforeCommit: true); }
    catch (SyntheticFailure) { afterEffectFailed = true; }
    Check(afterEffectFailed && await Points(account) == 37, "uncommitted balance update must roll back");
    Check(await Apply(afterEffect) && await Points(account) == 48, "both pending effects must be recoverable by retry");

    try
    {
        await Apply(firstAward with { Points = 999 });
        throw new InvalidOperationException("Reused ID with conflicting content was accepted.");
    }
    catch (ConflictingEvent) { Console.WriteLine("Mismatched payload rejected."); }
    Check(await Points(account) == 48, "mismatched event changed points");
    Console.WriteLine("Verified redelivery, competing attempts, rollback/retry, and identity conflicts.");

    async Task<(Award Award, ulong Tag, bool Redelivered)> Receive()
    {
        while (true)
        {
            var delivery = await channel.BasicGetAsync(queue, autoAck: false, cancellationToken: token);
            if (delivery is not null)
            {
                var item = JsonSerializer.Deserialize<Award>(delivery.Body.Span)
                    ?? throw new InvalidOperationException("Missing synthetic payload.");
                Check(delivery.BasicProperties.MessageId == item.Id, "message ID mismatch");
                return (item, delivery.DeliveryTag, delivery.Redelivered);
            }
            await Task.Delay(100, token);
        }
    }
}
finally { await Sql($"DROP SCHEMA {schema} CASCADE"); }

async Task<bool> Apply(Award award, bool failAfterClaim = false, bool failBeforeCommit = false)
{
    await using var conn = await db.OpenConnectionAsync(token);
    await using var tx = await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted, token);
    await using var claim = new NpgsqlCommand($"""
        INSERT INTO {schema}.processed VALUES (@id, @account, @points)
        ON CONFLICT (event_id) DO NOTHING
        """, conn, tx);
    claim.Parameters.AddWithValue("id", award.Id);
    claim.Parameters.AddWithValue("account", award.Account);
    claim.Parameters.AddWithValue("points", award.Points);

    if (await claim.ExecuteNonQueryAsync(token) == 0)
    {
        // A fresh Read Committed statement sees the row whose unique key defeated this insert.
        await using var prior = new NpgsqlCommand(
            $"SELECT account_id, points FROM {schema}.processed WHERE event_id = @id", conn, tx);
        prior.Parameters.AddWithValue("id", award.Id);
        await using (var reader = await prior.ExecuteReaderAsync(token))
        {
            if (!await reader.ReadAsync(token) || reader.GetString(0) != award.Account || reader.GetInt32(1) != award.Points)
                throw new ConflictingEvent();
        }
        await tx.CommitAsync(token);
        return false;
    }

    if (failAfterClaim) throw new SyntheticFailure();
    await using var effect = new NpgsqlCommand($"""
        INSERT INTO {schema}.balances AS balance VALUES (@account, @points)
        ON CONFLICT (account_id) DO UPDATE SET points = balance.points + EXCLUDED.points
        """, conn, tx);
    effect.Parameters.AddWithValue("account", award.Account);
    effect.Parameters.AddWithValue("points", award.Points);
    await effect.ExecuteNonQueryAsync(token);
    if (failBeforeCommit) throw new SyntheticFailure();
    await tx.CommitAsync(token);
    return true;
}

async Task<int> Points(string account)
{
    await using var cmd = new NpgsqlCommand($"SELECT points FROM {schema}.balances WHERE account_id = @account", setup);
    cmd.Parameters.AddWithValue("account", account);
    return (int)(await cmd.ExecuteScalarAsync(token) ?? 0);
}

async Task Sql(string sql)
{
    await using var cmd = new NpgsqlCommand(sql, setup);
    await cmd.ExecuteNonQueryAsync();
}

static string Required(string key) => Environment.GetEnvironmentVariable(key)
    ?? throw new InvalidOperationException("Run the disposable Compose lab.");
static void Check(bool ok, string note)
{
    if (!ok) throw new InvalidOperationException(note);
}
sealed record Award(string Id, string Account, int Points);
sealed class SyntheticFailure : Exception { }
sealed class ConflictingEvent : Exception { }
