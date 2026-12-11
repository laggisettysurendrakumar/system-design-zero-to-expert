# Redis

[Previous lesson](14-cache-invalidation.md) · [Module index](README.md) · [Next lesson](16-memcached.md)

## What it means

**Redis** is a networked data store commonly used for shared caching. It offers values and structures such as strings, hashes, counters and sorted sets. It can be configured with expiration, eviction, persistence and replication; those choices change its behavior.

## Why it matters

A fleet of booking API instances can reuse the same public event data instead of keeping separate copies. Redis still adds a network dependency and does not automatically load your database or enforce booking rules.

## Everyday analogy

A quick-access cabinet shared by all clerks can hold popular leaflets and counters. It is faster than repeatedly visiting the archive. If the cabinet runs out of room or is inaccessible, clerks need a safe way to continue without confusing the cabinet with the official ledger.

## Follow a booking request

1. Choose a key such as `catalog:v2:event:123:te` for a public event summary with Telugu text.
2. Read from Redis with a bounded timeout. On a miss, load from the source, set the value and its expiry together where possible, and protect concurrent fills.
3. Set a memory budget and choose an eviction policy that matches the role of this instance.
4. Authenticate and restrict service access. If records are important as more than a disposable cache, explicitly verify durability and failover; do not infer them from the name Redis.

## Worked example

A cache operation takes 3 ms, but a miss also needs an 80 ms origin call. Ignoring the fill and connection setup, a miss is roughly 83 ms, not 3 ms. The benefit depends on hit frequency and load saved; a rarely used key can add overhead on almost every request.

## Design tradeoffs and production signals

Choose Redis when shared low-latency lookups or its data structures are genuinely useful. Layer retries carefully during an outage and degrade within origin capacity. Monitor cache timeouts, memory use, evictions, connection counts, slow commands, and source pressure. Avoid mixing disposable cache and important state under an incompatible eviction policy.

## Practice

A Redis cache fails and every application instance starts querying SQL directly. What protects SQL besides restoring Redis?

<details>
<summary>Worked answer</summary>

Bound the number of concurrent fills, combine misses for popular keys, shed optional traffic, and serve approved stale local data where safe. Verify this failure path before depending on it.

</details>

[Primary reading](https://redis.io/docs/latest/develop/use/)
