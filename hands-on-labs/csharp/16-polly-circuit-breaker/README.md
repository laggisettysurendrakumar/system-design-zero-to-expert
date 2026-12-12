# Lab 16: Open and recover a real Polly circuit breaker

When a dependency repeatedly fails, a circuit breaker temporarily stops calling it. This runnable console app uses real **Polly v8** and a synthetic catalog dependency. A controllable clock exercises the normal open, half-open and closed transitions without a real outage or arbitrary sleeps.

Start with the [Circuit Breaker lesson](../../../08-architecture-patterns/06-circuit-breaker.md).

## 1. Run it

Install the .NET 10 SDK. From the repository root:

```sh
dotnet run -c Release --project hands-on-labs/csharp/16-polly-circuit-breaker/CircuitBreakerLab.csproj
```

The console observes an open circuit, a failed half-open trial that reopens it, and a later successful trial that closes it. It also asserts that short-circuited requests do not increase the origin call count.

## 2. Trace the policy

1. [Program.cs](Program.cs) creates one reusable pipeline. Its exception predicate counts synthetic `HttpRequestException` failures; a separate request validation problem would not meet that predicate.
2. At least two sampled operations are required and the demo threshold is a 100% failure ratio over its sample. The first failure leaves the circuit closed; the second opens it.
3. Just before the two-second break expires, Polly throws `BrokenCircuitException` without invoking the dependency. Outside a lab, the caller needs a clear degraded response for optional work.
4. Once the controlled clock goes beyond the break, the next attempt becomes a probe. Successful work closes the circuit; merely waiting without sending the next request does not prove recovery.
5. `LabClock` drives both wall time and monotonic timestamps for this serial exercise. No actual network calls are made.

## 3. Know the limits

These thresholds are intentionally tiny, not recommended production defaults. Reuse a pipeline for the correct dependency scope; sharing it across unrelated destinations can block healthy work, and one pipeline per request forgets all history. Pair it with appropriate timeouts and caller budgets, and record circuit transitions and observed failure rates. A breaker is not retry, fallback or proof that an earlier write did not succeed.

**Practice:** Why not return a successful payment fallback when the circuit opens? The open state says that a dependency is temporarily avoided. It cannot establish a customer's payment outcome.

[Polly circuit breaker strategy](https://www.pollydocs.org/strategies/circuit-breaker.html)
