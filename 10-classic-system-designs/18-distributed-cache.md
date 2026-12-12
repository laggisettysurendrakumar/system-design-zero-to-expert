# Distributed Cache

[Previous case](17-centralized-logging-platform.md) · [Case index](README.md) · [Next case](19-feature-flag-management.md)

**Before you start.** Understand cache-aside, expiration and a key’s owner.

**Learning objective.** Design a cache that protects the source even when an entire node disappears.

## What we are building

A distributed cache shares copies across app instances and spreads keys over several cache nodes. The product problem is bounding stale answers and source load when the cache stops helping.

## Scope and promises

Cache public event data, not authoritative seat claims. Assume 10,000 reads/s, 1 KB typical cached value, a working set of 2 million values, and a five-minute maximum reuse window under the stated source freshness assumptions. A single event can dominate demand.

## Size the first version

Two million KB is roughly 2 GB of payload before overhead and extra copies. At 95% hits around 500 reads/s reach origin, while a cold cache can send up to 10,000/s. Protect origin admission independently of cache health.

## API and stored state

The client uses versioned keys, `get`, and conditional fill where required. Keys include relevant visibility and language dimensions. Configure expiry, eviction and membership routing. Source data and deletion markers remain authoritative elsewhere.

## Follow the request

1. Route by a stable mapping and check for a usable version.
2. Coalesce concurrent loads, bound source traffic, and cache results with a suitable lifetime.
3. On update, invalidate or advance generation; reject late obsolete fills when needed.
4. For read-heavy hot keys, replicate or cache closer to users only when freshness allows. Reroute carefully after a node failure.

## Failure and recovery

A restart drops one cache node and reroutes its keys. Most are cold and one event receives a surge. Cap refills, serve bounded stale data only where approved, and let the authoritative checkout path retain its capacity. Track remapped keys, cache age, per-node request skew and origin saturation.

## High-level design (HLD)

A cinema service reads public summaries through a client that maps each key to a cache owner. The client validates age and version before returning a hit. On a miss, combine concurrent requests for the same key and limit total source access across unrelated keys. A source version travels with each result. Invalidations raise the minimum acceptable generation so a delayed refill cannot reintroduce a withdrawn show. The authoritative inventory service handles holds independently.

```mermaid
flowchart TD
  A["Catalog caller"] --> B["Cache client and owner selection"]
  B --> C["Cache node pool"]
  D["Bounded miss coordinator"]
  D --> E["Catalog source"]
  E --> F["Versioned source records"]
  C -->|Miss| D
  E -->|Conditional refill| C
```

## Low-level design (LLD) and data model

Use Key(tenant, event, language, schemaVersion) and Entry(sourceVersion, generatedAt, expiresAt, payload). Retain a generation floor independently of expiring payloads when stale resurrection is unacceptable. Evaluate freshness from the original source timestamp. A value already four minutes old has at most one minute left under the five-minute policy. Use an atomic comparison when publishing and release the in-flight marker even if a loader fails. Avoid treating a source timeout as proof that an event does not exist.

## Cinema walkthrough

1. A buyer opens the Telugu summary for a premiere. The first request loads version 7. Other simultaneous requests share its pending result.
2. The manager changes the room and advances the valid generation to 8. A delayed version 7 fill is discarded and readers reload.
3. A cache node disappears. Limit fallback requests and shed optional poster metadata first. Continue checking actual seat ownership in Booking.

**Compare another domain.** A weather service can reuse forecast summaries briefly but must withdraw a canceled bulletin promptly. Assign different freshness and removal policies to products sharing the same infrastructure.

## Cost model and scaling stages

Two million 1 kB values occupy about 2 GB. With a second copy and 50% illustrative overhead, allow about 6 GB before failover margin. At 0.05 units per GB-hour that is 0.30 units hourly. If the origin sustains only 800 reads per second, a 10,000-read workload needs at least 92% hits without other protection. A cold start exceeds that limit by 9,200 reads per second.

1. **Start.** Use a small shared pool and measure source load on a cold start.
2. **Scale.** Partition by stable key, monitor the busiest node and add bounded local copies for hot public values.
3. **Recover.** Restore owners gradually, keep fallback admission limited and verify current deletion markers before treating cache hits as safe again.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
origin_limit = 800
for hit_percent in [95,92,80,0]:
    misses = 10000*(100-hit_percent)//100
    print(max(0,misses-origin_limit),end=" ")
```

Expected output

```text
0 0 1200 9200
```

The output counts requests per second beyond source capacity before coalescing or load shedding. Lab 07 demonstrates combining same-key misses. Repeat the calculation when every miss belongs to a different event.

## Tradeoffs and production signals

Choose shared cache size by working-set bytes and access traces, not key counts alone. Replication raises cost and introduces freshness considerations. Keep durable correctness outside volatile cache and test total cache loss separately from a single-node failover.

## Practice

Can adding cache nodes fix a hot key without changing how requests for that key are routed?

<details>
<summary>Worked answer</summary>

Not reliably. The key can remain concentrated on one node. Use an appropriate read-spreading design and verify version behavior, or reduce the frequency or size of those reads.

</details>

## Interview scenario

Can a successful node replacement still trigger a prolonged outage?

<details>
<summary>Worked answer</summary>

Yes. A healthy but empty node can send a surge to the origin. Pace traffic, warm only high-value keys and measure origin latency alongside cache readiness. Stop expansion if origin queues grow.

</details>

## What to remember

Treat cache loss as a source-capacity problem and treat invalidation as a version-ordering problem.

## Further reading and practice

[C# lab — cache stampede](../hands-on-labs/csharp/07-cache-stampede/README.md)

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
