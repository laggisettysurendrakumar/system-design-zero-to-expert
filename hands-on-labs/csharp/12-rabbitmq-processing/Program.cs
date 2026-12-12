using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

var host = Required("RABBIT_HOST");
var suffix = Guid.NewGuid().ToString("N");
var work = $"course.receipts.{suffix}";
var dead = work + ".dead";
var factory = new ConnectionFactory
{
    HostName = host,
    UserName = Required("RABBIT_USER"),
    Password = Required("RABBIT_PASSWORD"),
    AutomaticRecoveryEnabled = false
};

using var budget = new CancellationTokenSource(TimeSpan.FromSeconds(30));
var token = budget.Token;
await using var connection = await factory.CreateConnectionAsync(token);
await using var publishing = await connection.CreateChannelAsync(
    new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), token);
await using var worker = await connection.CreateChannelAsync(cancellationToken: token);

await publishing.QueueDeclareAsync(dead, durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: token);
await publishing.QueueDeclareAsync(work, durable: true, exclusive: false, autoDelete: false,
    arguments: new Dictionary<string, object?>
    {
        ["x-dead-letter-exchange"] = "",
        ["x-dead-letter-routing-key"] = dead
    }, cancellationToken: token);

await Publish("receipt-001", JsonSerializer.Serialize(new ReceiptJob("B-101")));
var first = await Next(worker, work);
Check(first.BasicProperties.MessageId == "receipt-001" && !first.Redelivered, "first delivery should be new");
await worker.BasicNackAsync(first.DeliveryTag, multiple: false, requeue: true, cancellationToken: token);

var again = await Next(worker, work);
var decoded = JsonSerializer.Deserialize<ReceiptJob>(again.Body.Span);
Check(again.Redelivered && again.BasicProperties.MessageId == "receipt-001" &&
    decoded?.BookingId == "B-101", "broker should redeliver the same job");
await worker.BasicAckAsync(again.DeliveryTag, multiple: false, cancellationToken: token);
await worker.CloseAsync(cancellationToken: token);
await using var verifier = await connection.CreateChannelAsync(cancellationToken: token);
Check(await verifier.BasicGetAsync(work, autoAck: false, cancellationToken: token) is null,
    "an acknowledged delivery must stay gone when the original channel closes");

await Publish("receipt-bad", "not-json-demo");
var malformed = await Next(verifier, work);
try
{
    JsonSerializer.Deserialize<ReceiptJob>(malformed.Body.Span);
    throw new InvalidOperationException("Malformed fixture unexpectedly parsed");
}
catch (JsonException)
{
    await verifier.BasicNackAsync(malformed.DeliveryTag, multiple: false, requeue: false, cancellationToken: token);
}

var deadMessage = await Next(verifier, dead);
Check(deadMessage.BasicProperties.MessageId == "receipt-bad", "permanent failure should reach DLQ");
Check(Encoding.UTF8.GetString(deadMessage.Body.Span) == "not-json-demo", "DLQ should preserve fixture body");
await verifier.BasicAckAsync(deadMessage.DeliveryTag, multiple: false, cancellationToken: token);
Console.WriteLine("RabbitMQ checks passed: publisher confirmation, explicit requeue, manual ack, and dead-letter.");

async Task Publish(string id, string body)
{
    await publishing.BasicPublishAsync("", work, mandatory: true,
        new BasicProperties { MessageId = id, ContentType = "application/json", Persistent = true },
        Encoding.UTF8.GetBytes(body), token);
}

async Task<BasicGetResult> Next(IChannel channel, string queue)
{
    while (true)
    {
        var delivery = await channel.BasicGetAsync(queue, autoAck: false, cancellationToken: token);
        if (delivery is not null) return delivery;
        await Task.Delay(100, token);
    }
}

static string Required(string name) => Environment.GetEnvironmentVariable(name)
    ?? throw new InvalidOperationException("Run via the isolated Compose exercise.");

static void Check(bool good, string note)
{
    if (!good) throw new InvalidOperationException(note);
}

sealed record ReceiptJob(string BookingId);
