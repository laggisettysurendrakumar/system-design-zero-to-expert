using System.Text.Json;
using Confluent.Kafka;
using Confluent.Kafka.Admin;

var bootstrap = Environment.GetEnvironmentVariable("KAFKA_BOOTSTRAP")
    ?? throw new InvalidOperationException("Run the isolated Kafka Compose exercise.");
var runId = Guid.NewGuid().ToString("N");
var topic = $"course-bookings-{runId}";
var group = $"course-receipts-{runId}";

using (var admin = new AdminClientBuilder(new AdminClientConfig { BootstrapServers = bootstrap }).Build())
{
    await admin.CreateTopicsAsync(new[]
    {
        new TopicSpecification { Name = topic, NumPartitions = 1, ReplicationFactor = 1 }
    }, new CreateTopicsOptions { OperationTimeout = TimeSpan.FromSeconds(10), RequestTimeout = TimeSpan.FromSeconds(15) });
}

using (var producer = new ProducerBuilder<string, string>(new ProducerConfig
{
    BootstrapServers = bootstrap,
    EnableIdempotence = true,
    Acks = Acks.All,
    MessageTimeoutMs = 10_000
}).Build())
{
    foreach (var kind in new[] { "BookingConfirmed", "ReceiptRequested" })
    {
        var value = JsonSerializer.Serialize(new BookingEvent("B-101", kind));
        var result = await producer.ProduceAsync(topic, new Message<string, string> { Key = "B-101", Value = value });
        Console.WriteLine($"Published {kind}: partition {result.Partition.Value}, offset {result.Offset.Value}");
    }
}

var first = Take(group, "BookingConfirmed", commit: false);
var replayed = Take(group, "BookingConfirmed", commit: true);
Check(Same(first, replayed) && first.Kind == "BookingConfirmed", "uncommitted record should be repeated");

var second = Take(group, "ReceiptRequested", commit: true);
Check(second.Kind == "ReceiptRequested" && second.Key == first.Key && second.Partition == first.Partition &&
    second.Offset == first.Offset + 1, "committed group should continue to the next record in the partition");

var independent = Take($"course-analytics-{runId}", "BookingConfirmed", commit: false);
Check(Same(independent, first), "a different group has its own offset");
Console.WriteLine("Kafka checks passed: publish, uncommitted replay, committed progress, independent group.");

Seen Take(string groupId, string expectedKind, bool commit)
{
    using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
    {
        BootstrapServers = bootstrap,
        GroupId = groupId,
        AutoOffsetReset = AutoOffsetReset.Earliest,
        EnableAutoCommit = false,
        EnableAutoOffsetStore = false,
        AllowAutoCreateTopics = false,
        SocketTimeoutMs = 8_000
    }).Build();
    using var budget = new CancellationTokenSource(TimeSpan.FromSeconds(15));
    consumer.Subscribe(topic);
    try
    {
        var record = consumer.Consume(budget.Token);
        var data = JsonSerializer.Deserialize<BookingEvent>(record.Message.Value)
            ?? throw new InvalidOperationException("Missing demo event.");
        Check(record.Message.Key == data.BookingId && data.BookingId == "B-101" && data.Kind == expectedKind,
            "validate the exact expected key and event kind before committing");
        // This lab validates and prints; a real consumer first persists its idempotent business effect.
        if (commit) consumer.Commit(record);
        Console.WriteLine($"Consumed {data.Kind}: partition {record.Partition.Value}, offset {record.Offset.Value}, commit={commit}");
        return new Seen(record.Message.Key, data.Kind, record.Partition.Value, record.Offset.Value);
    }
    finally { consumer.Close(); }
}

static bool Same(Seen a, Seen b) => a == b;
static void Check(bool condition, string note)
{
    if (!condition) throw new InvalidOperationException(note);
}

sealed record BookingEvent(string BookingId, string Kind);
sealed record Seen(string Key, string Kind, int Partition, long Offset);
