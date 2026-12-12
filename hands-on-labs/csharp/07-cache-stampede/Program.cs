const int count = 16;

var uncoordinated = new ControlledCatalog();
var misses = Enumerable.Range(0, count)
    .Select(_ => uncoordinated.Read("event", CancellationToken.None)).ToArray();
Check(uncoordinated.Reads == count, "baseline should send sixteen reads");
uncoordinated.Gate.SetResult(true);
await Task.WhenAll(misses);
Console.WriteLine($"No coalescing: {count} callers -> {uncoordinated.Reads} origin reads");

var source = new ControlledCatalog();
var cache = new SingleFlightCache(source.Read);
using var registered = new SemaphoreSlim(0, count);
var start = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
var shared = Enumerable.Range(0, count).Select(_ => Task.Run(async () =>
{
    await start.Task;
    var pending = cache.Get("event");
    registered.Release();
    return await pending;
})).ToArray();
start.SetResult(true);
using (var registrationDeadline = new CancellationTokenSource(TimeSpan.FromSeconds(3)))
{
    for (var i = 0; i < count; i++) await registered.WaitAsync(registrationDeadline.Token);
}
Check(source.Reads == 1, "concurrently started same-key misses should share one origin read");
source.Gate.SetResult(true);
var replies = await Task.WhenAll(shared);
Check(replies.All(x => x == "event-catalog"), "all callers should get the same value");
await cache.Get("event");
Check(source.Reads == 1, "warm hit should avoid origin");
Console.WriteLine($"Single flight: {count} callers -> {source.Reads} origin read");

var cancelSource = new ControlledCatalog();
var cancelCache = new SingleFlightCache(cancelSource.Read);
using (var cts = new CancellationTokenSource())
{
    var impatient = cancelCache.Get("event", cts.Token);
    var patient = cancelCache.Get("event");
    cts.Cancel();
    await Expect<OperationCanceledException>(impatient);
    Check(cancelSource.Reads == 1, "caller cancellation should not start a second load");
    cancelSource.Gate.SetResult(true);
    Check(await patient == "event-catalog", "one caller must not cancel another caller's work");
}

var retrySource = new ControlledCatalog();
var retryCache = new SingleFlightCache(retrySource.Read);
var first = retryCache.Get("event");
var other = retryCache.Get("event");
retrySource.Gate.SetException(new InvalidOperationException("synthetic origin failure"));
await Expect<InvalidOperationException>(first);
await Expect<InvalidOperationException>(other);
retrySource.Reset();
var retry = retryCache.Get("event");
Check(retrySource.Reads == 2, "failed load must be eligible for a new attempt");
retrySource.Gate.SetResult(true);
Check(await retry == "event-catalog", "retry must work after previous failure");

var independent = new ControlledCatalog();
var independentCache = new SingleFlightCache(independent.Read);
var one = independentCache.Get("show-a");
var two = independentCache.Get("show-b");
Check(independent.Reads == 2, "different keys must not block one another");
independent.Gate.SetResult(true);
Check(await one == "show-a-catalog" && await two == "show-b-catalog", "keys stay separate");
Console.WriteLine("Cancel-one, failure-and-retry, and separate-key checks passed.");

static void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
}

static async Task Expect<TException>(Task work) where TException : Exception
{
    try { await work; }
    catch (TException) { return; }
    throw new InvalidOperationException($"Expected {typeof(TException).Name}");
}

// The gate arranges overlapping origin reads deterministically rather than racing a sleep.
sealed class ControlledCatalog
{
    private int _reads;
    internal int Reads => Volatile.Read(ref _reads);
    internal TaskCompletionSource<bool> Gate { get; private set; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal async Task<string> Read(string key, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _reads);
        await Gate.Task.WaitAsync(cancellationToken);
        return key + "-catalog";
    }

    internal void Reset() => Gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
}
