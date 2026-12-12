using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using StackExchange.Redis;

const string queue = "course.notification.pending";
const string dead = "course.notification.dead";
const string prefix = "course:inbox:";
using var shutdown = new CancellationTokenSource();
using var sigterm = OperatingSystem.IsWindows() ? null :
    PosixSignalRegistration.Create(PosixSignal.SIGTERM, context =>
    {
        context.Cancel = true;
        shutdown.Cancel();
    });
Console.CancelKeyPress += (_, e) => { e.Cancel = true; shutdown.Cancel(); };
var token = shutdown.Token;

if (args is ["inspect", var key] && ValidId(key))
{
    using var redis = await OpenInbox();
    var stored = await redis.GetDatabase().StringGetAsync(prefix + key);
    Console.WriteLine(stored.HasValue ? stored.ToString() : "PENDING");
    return 0;
}

if (args is not (["worker"] or ["worker-drain", _] or ["counts"] or ["peek-dead"] or ["publish", _, _]))
{
    Console.Error.WriteLine("publish <id> <welcome|reminder>; inspect <id>; counts; peek-dead; worker; worker-drain <max>");
    return 2;
}
var factory = new ConnectionFactory
{
    HostName = Require("RABBIT_HOST"),
    UserName = Require("RABBIT_USER"),
    Password = Require("RABBIT_PASSWORD"),
    AutomaticRecoveryEnabled = false,
    RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
    ContinuationTimeout = TimeSpan.FromSeconds(6)
};
try
{
    await using var connection = await factory.CreateConnectionAsync(token);
    var publish = args[0] == "publish";
    await using var channel = await connection.CreateChannelAsync(
        new CreateChannelOptions(publisherConfirmationsEnabled: publish,
            publisherConfirmationTrackingEnabled: publish), token);
    await channel.QueueDeclareAsync(dead, true, false, false, null, cancellationToken: token);
    await channel.QueueDeclareAsync(queue, true, false, false, new Dictionary<string, object?>
    {
        ["x-dead-letter-exchange"] = "",
        ["x-dead-letter-routing-key"] = dead
    }, cancellationToken: token);

    if (args is ["publish", var id, var template])
    {
        var message = new Notice(id, template);
        if (!Valid(message)) return 2;
        await channel.BasicPublishAsync("", queue, mandatory: true,
            new BasicProperties { MessageId = message.Id, ContentType = "application/json", Persistent = true },
            JsonSerializer.SerializeToUtf8Bytes(message), token);
        Console.WriteLine("QUEUED " + id);
        return 0;
    }
    if (args is ["counts"])
    {
        var pending = await channel.MessageCountAsync(queue, token);
        var rejected = await channel.MessageCountAsync(dead, token);
        Console.WriteLine($"COUNTS {pending} {rejected}");
        return 0;
    }

    if (args is ["peek-dead"])
    {
        var item = await channel.BasicGetAsync(dead, autoAck: false, cancellationToken: token);
        if (item is null) { Console.WriteLine("EMPTY"); return 0; }
        var rejected = JsonSerializer.Deserialize<Notice>(item.Body.Span);
        object? header = null;
        item.BasicProperties.Headers?.TryGetValue("x-first-death-reason", out header);
        var reason = header is byte[] bytes ? Encoding.UTF8.GetString(bytes) : header?.ToString();
        await channel.BasicNackAsync(item.DeliveryTag, multiple: false, requeue: true, cancellationToken: token);
        Console.WriteLine(JsonSerializer.Serialize(new { Notice = rejected, Reason = reason }));
        return 0;
    }
    var max = int.MaxValue;
    if (args[0] == "worker-drain")
    {
        if (!int.TryParse(args[1], out max) || max < 1 || max > 100) return 2;
        shutdown.CancelAfter(TimeSpan.FromSeconds(20));
    }
    using var inbox = await OpenInbox();
    var db = inbox.GetDatabase();
    var crashId = Environment.GetEnvironmentVariable("LAB_CRASH_ID");
    for (var processed = 0; processed < max && !token.IsCancellationRequested;)
    {
        var d = await channel.BasicGetAsync(queue, autoAck: false, cancellationToken: token);
        if (d is null)
        {
            await Task.Delay(100, token);
            continue;
        }
        processed++;
        Notice? note = null;
        if (d.Body.Length <= 1024)
        {
            try { note = JsonSerializer.Deserialize<Notice>(d.Body.Span); }
            catch (JsonException) { }
        }
        if (note is null || !Valid(note) || note.Id != d.BasicProperties.MessageId)
        {
            await channel.BasicRejectAsync(d.DeliveryTag, requeue: false, cancellationToken: token);
            Console.WriteLine("REJECTED INVALID");
            continue;
        }
        if (d.Redelivered) Console.WriteLine("REDELIVERED " + note.Id);

        // One atomic write is the modeled side effect: an inbox receipt with this ID can only be created once.
        var receipt = new Receipt(note, Guid.NewGuid().ToString("N"));
        var redisKey = prefix + note.Id;
        if (await db.StringSetAsync(redisKey, JsonSerializer.Serialize(receipt), when: When.NotExists))
        {
            Console.WriteLine("DELIVERED " + note.Id);
            if (note.Id == crashId)
            {
                Console.WriteLine("CRASH BEFORE ACK " + note.Id);
                Environment.Exit(73);
            }
        }
        else
        {
            var prior = await db.StringGetAsync(redisKey);
            if (!prior.HasValue) throw new InvalidOperationException("Inbox receipt unexpectedly missing.");
            if (JsonSerializer.Deserialize<Receipt>(prior.ToString())?.Notice != note)
            {
                await channel.BasicRejectAsync(d.DeliveryTag, requeue: false, cancellationToken: token);
                Console.WriteLine("REJECTED CONFLICT " + note.Id);
                continue;
            }
            Console.WriteLine("DUPLICATE " + note.Id);
        }
        await channel.BasicAckAsync(d.DeliveryTag, multiple: false, cancellationToken: token);
    }
    return token.IsCancellationRequested && args[0] == "worker-drain" ? 3 : 0;
}
catch (OperationCanceledException) when (token.IsCancellationRequested)
{
    return args[0] == "worker-drain" ? 3 : 0;
}

static bool ValidId(string? id) => id is { Length: >= 1 and <= 32 } &&
    id.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-');
static bool Valid(Notice note) => ValidId(note.Id) && note.Template is "welcome" or "reminder";
static async Task<ConnectionMultiplexer> OpenInbox()
{
    var options = ConfigurationOptions.Parse(Require("REDIS_ENDPOINT"));
    options.AbortOnConnectFail = true;
    options.ConnectTimeout = 3000;
    options.AsyncTimeout = 3000;
    return await ConnectionMultiplexer.ConnectAsync(options);
}
static string Require(string key) => Environment.GetEnvironmentVariable(key) ??
    throw new InvalidOperationException("Use the lab Compose stack.");
sealed record Notice(string Id, string Template);
sealed record Receipt(Notice Notice, string DeliveryId);
