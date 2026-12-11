# Time to Live (TTL)

[Previous lesson](12-lru-lfu-and-fifo.md) · [Module index](README.md) · [Next lesson](14-cache-invalidation.md)

## What it means

**Time to live (TTL)** is the duration after which a cached value is no longer eligible for ordinary reuse. It controls the lifetime of a copy, not how long the original record exists. Capacity eviction and explicit invalidation can remove the copy sooner.

## Why it matters

A cache may not receive every source change. A TTL limits how long a particular cached snapshot can be reused without checking the source, but it does not guarantee end-to-end freshness if a refresh itself reads stale data.

## Everyday analogy

A notice says “use this price list for five minutes after printing.” That discourages indefinite reuse. If the printer got its numbers from yesterday's file, a fresh printout can still contain old prices.

## Follow a booking request

1. Set the event summary TTL from an explicit freshness target.
2. Save its source version or last-updated time alongside the cache timestamp.
3. On expiry, fetch from a source that meets the required freshness, or serve a clearly bounded stale response only if the route permits it.
4. Spread expiry times slightly for groups of unrelated hot keys, while keeping the longest TTL within the freshness budget.

## Worked example

If entries normally live five minutes, adding random variation of ±30 seconds means some entries can last 5 minutes 30 seconds. If five minutes is a hard upper bound, choose a range such as 4:30–5:00 instead. A cached value can already be old when inserted, so include source lag in a strict budget.

## Design tradeoffs and production signals

Choose TTL per data class. Long TTLs improve reuse but raise the importance of write invalidation. Short TTLs increase source reads. Consider whether each read renews the expiry; sliding renewal can keep a busy key stale indefinitely unless you also set a maximum age. Track serve age and expirations separately from memory evictions.

## Practice

A value was copied from a 20-second-lagging replica and cached for 60 seconds. Is the oldest observed value necessarily just 60 seconds old?

<details>
<summary>Worked answer</summary>

No. It can be about 80 seconds behind a relevant update, given the example lag and no other limits. Measure source version or age when the freshness promise matters.

</details>

[Primary reading](https://redis.io/docs/latest/commands/expire/)
