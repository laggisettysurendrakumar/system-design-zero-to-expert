# Lab 07: Prevent a cache stampede with a C# console app

A cache stampede happens when many callers miss the same popular key and all ask the origin to rebuild it. This app models the origin and cache in one process to make the timing reproducible. It complements the real Redis exercise in Lab 06; it does not claim distributed coordination.

Start with [Cache Stampede](../../../05-caching/18-cache-stampede.md) for the design intuition.

## 1. Run the exercise

Install the .NET 10 SDK. From the repository root:

```sh
dotnet run -c Release --project hands-on-labs/csharp/07-cache-stampede/StampedeLab.csproj
```

Expected output:

```text
No coalescing: 16 callers -> 16 origin reads
Single flight: 16 callers -> 1 origin read
Cancel-one, failure-and-retry, and separate-key checks passed.
```

A failed assertion exits nonzero. No Redis, other containers or external services are needed for this controlled exercise.

## 2. Follow the implementation

1. [Program.cs](Program.cs) uses a completion gate to hold all origin calls open. A separate start gate releases sixteen tasks to contend for the empty cache. They all register their pending calls before the origin is allowed to return, within a bounded test deadline.
2. On a cold read, [SingleFlightCache.cs](SingleFlightCache.cs) puts a lazy task into a per-key dictionary. Competing callers share the stored task. A different key gets an independent task.
3. The loader rechecks the cache in case a previous fill completed after the first lookup. It sets the cache only after a successful source response.
4. Waiting callers can time out or cancel independently. The shared loader has its own cancellation budget. Its source must honor cancellation for this bound to hold, as the fixture does.
5. The flight is removed after success or failure; otherwise a failed task could be reused indefinitely. A new request can retry after a failing origin has recovered.

## 3. Keep the scope honest

The cache deliberately omits time-based expiry and mutation; a new process supplies a deterministic cold key. There is no global cap on distinct keys and no distributed lock. Two replicas could still each start one fill. To run this in production, bound key growth and origin concurrency, add an explicit freshness policy, and decide whether synchronized expiry, a shared coordinator or a bounded stale copy is appropriate.

**Practice:** What if the first caller gives up after 100 ms but fourteen others can wait? Canceling only that caller's wait preserves the shared load. Cancel it for everyone only if the overall origin budget expires or an explicitly designed policy says nobody still needs it.
