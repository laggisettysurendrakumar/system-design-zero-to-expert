# Distributed Cache

[Previous case](17-centralized-logging-platform.md) · [Case index](README.md) · [Next case](19-feature-flag-management.md)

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

## Tradeoffs and production signals

Choose shared cache size by working-set bytes and access traces, not key counts alone. Replication raises cost and introduces freshness considerations. Keep durable correctness outside volatile cache and test total cache loss separately from a single-node failover.

## Practice

Can adding cache nodes fix a hot key without changing how requests for that key are routed?

<details>
<summary>Worked answer</summary>

Not reliably. The key can remain concentrated on one node. Use an appropriate read-spreading design and verify version behavior, or reduce the frequency or size of those reads.

</details>

[Further reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
