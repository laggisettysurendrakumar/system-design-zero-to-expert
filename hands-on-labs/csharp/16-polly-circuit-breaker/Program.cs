using Polly;
using Polly.CircuitBreaker;

var clock = new LabClock();
var state = new CircuitBreakerStateProvider();
var transitions = new List<string>();
var origin = new CatalogOrigin();
var pipeline = new ResiliencePipelineBuilder<string> { TimeProvider = clock }
    .AddCircuitBreaker(new CircuitBreakerStrategyOptions<string>
    {
        ShouldHandle = new PredicateBuilder<string>().Handle<HttpRequestException>(),
        FailureRatio = 1.0,
        MinimumThroughput = 2,
        SamplingDuration = TimeSpan.FromSeconds(10),
        BreakDuration = TimeSpan.FromSeconds(2),
        StateProvider = state,
        OnOpened = _ => Record("open"),
        OnHalfOpened = _ => Record("half-open"),
        OnClosed = _ => Record("closed")
    }).Build();

Check(state.CircuitState == CircuitState.Closed, "closed initially");
await Expect<HttpRequestException>(Call);
Check(state.CircuitState == CircuitState.Closed, "one failure below minimum throughput");
await Expect<HttpRequestException>(Call);
Check(state.CircuitState == CircuitState.Open, "two qualifying failures open the breaker");

clock.Advance(TimeSpan.FromMilliseconds(1999));
await Expect<BrokenCircuitException>(Call);
Check(origin.Calls == 2, "open circuit did not call the dependency");

clock.Advance(TimeSpan.FromMilliseconds(2));
await Expect<HttpRequestException>(Call);
Check(origin.Calls == 3 && state.CircuitState == CircuitState.Open, "failed trial reopens the circuit");
await Expect<BrokenCircuitException>(Call);
Check(origin.Calls == 3, "reopened circuit skips the dependency");

origin.Fails = false;
clock.Advance(TimeSpan.FromMilliseconds(2001));
Check(await Call() == "Example concert", "the later half-open trial succeeded");
Check(origin.Calls == 4 && state.CircuitState == CircuitState.Closed, "successful probe closes the breaker");
Check(transitions.SequenceEqual(new[] { "open", "half-open", "open", "half-open", "closed" }), "expected Polly transition callbacks");
Check(await Call() == "Example concert" && origin.Calls == 5, "closed circuit serves later callers");
Console.WriteLine("Polly checks passed: open, short-circuit, half-open probe, and recovery.");

ValueTask Record(string item)
{
    transitions.Add(item);
    Console.WriteLine($"Circuit: {item}");
    return ValueTask.CompletedTask;
}

ValueTask<string> Call() => pipeline.ExecuteAsync(origin.Read);

static async Task Expect<T>(Func<ValueTask<string>> call) where T : Exception
{
    try { await call(); }
    catch (T) { return; }
    throw new InvalidOperationException($"Expected {typeof(T).Name}.");
}

static void Check(bool ok, string detail)
{
    if (!ok) throw new InvalidOperationException(detail);
}

sealed class CatalogOrigin
{
    internal int Calls { get; private set; }
    internal bool Fails { get; set; } = true;
    internal ValueTask<string> Read(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        Calls++;
        return Fails
            ? ValueTask.FromException<string>(new HttpRequestException("synthetic transport failure"))
            : ValueTask.FromResult("Example concert");
    }
}

sealed class LabClock : TimeProvider
{
    private long _ticks;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch.AddTicks(_ticks);
    public override long GetTimestamp() => _ticks;
    internal void Advance(TimeSpan elapsed) => _ticks += elapsed.Ticks;
}
