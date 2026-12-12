using System.Diagnostics;
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

sealed record BusSettings(string Role, bool CrashOnRelease);
sealed class Bus(BusSettings config, Store db) : BackgroundService
{
    public static readonly ActivitySource Source = new("Course.Commerce");
    private static string Queue(string role) => "course.commerce." + role;
    public static string Require(string key) => Environment.GetEnvironmentVariable(key) ??
        throw new InvalidOperationException("Use the lab Compose configuration.");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = Require("RABBIT_HOST"), UserName = Require("RABBIT_USER"),
            Password = Require("RABBIT_PASSWORD"), AutomaticRecoveryEnabled = false,
            ContinuationTimeout = TimeSpan.FromSeconds(5)
        };
        await using var connection = await factory.CreateConnectionAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(new CreateChannelOptions(
            publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), stoppingToken);
        foreach (var role in new[] { "orders", "inventory", "payments" })
            await channel.QueueDeclareAsync(Queue(role), true, false, false, null, cancellationToken: stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            var work = false;
            if (await db.ReadPending(stoppingToken) is { } pending)
            {
                var message = JsonSerializer.Deserialize<Envelope>(pending.Body)!;
                await channel.BasicPublishAsync("", Queue(pending.Destination), mandatory: true,
                    new BasicProperties { MessageId = message.Id.ToString(), Persistent = true },
                    Encoding.UTF8.GetBytes(pending.Body), stoppingToken);
                await db.MarkSent(pending.Sequence, stoppingToken);
                work = true;
            }

            var received = await channel.BasicGetAsync(Queue(config.Role), autoAck: false, cancellationToken: stoppingToken);
            if (received is not null)
            {
                var e = JsonSerializer.Deserialize<Envelope>(received.Body.Span) ??
                    throw new InvalidOperationException("Missing internal event.");
                if (e.Id.ToString() != received.BasicProperties.MessageId)
                    throw new InvalidOperationException("Unexpected internal message ID.");
                var hasParent = ActivityContext.TryParse(e.Trace, null, isRemote: true, out var parent);
                using var span = Source.StartActivity(e.Kind, ActivityKind.Consumer, hasParent ? parent : default);
                var applied = await db.Apply(e, stoppingToken);
                span?.Stop(); // export before the intentionally abrupt exit below
                Console.WriteLine($"{(applied ? "APPLIED" : "REPLAY")} {e.Kind} {e.OrderId} redelivered={received.Redelivered}");
                if (applied && config is { Role: "inventory", CrashOnRelease: true } &&
                    e.Kind == "Release" && e.OrderId == "reject-1")
                    Environment.Exit(74);
                await channel.BasicAckAsync(received.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                work = true;
            }
            if (!work) await Task.Delay(90, stoppingToken);
        }
    }
}
