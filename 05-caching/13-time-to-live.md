# Time to Live (TTL)

[Previous lesson](12-lru-lfu-and-fifo.md) · [Module index](README.md) · [Next lesson](14-cache-invalidation.md)

**Before you start.** Calculate elapsed time from a timestamp.

**Learning objective.** Select an expiry that fits an end-to-end freshness budget.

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

## Decision walkthrough — Read show time

A cinema promises schedule corrections within 60 seconds. The upstream feed may already be 20 seconds old and a refresh may take five seconds. That leaves at most 35 seconds of additional reuse under these bounds. If each layer starts a fresh 60-second timer, a browser can still display yesterday’s room after the application refreshes. Carry the original generation time or absolute expiry through the layers.

```mermaid
flowchart TD
  A["Read show time"] --> B{"Within age budget?"}
  B -->|Yes| C["Display schedule"]
  B -->|No| D["Request fresh copy"]
  D --> E{"New source timestamp valid?"}
  E -->|Yes| C
  E -->|No| F["Hide uncertain time"]
```

**A second domain.** A bus arrival app receives a position every 15 seconds. Resetting expiry whenever a passenger reads it can keep a busy route looking live after the tracker disconnects. Mark the position unavailable when its source age exceeds the limit.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
created = 100
expires = created + 35
for now in [100,134,135,150]:
    print(max(0,expires-now), end=" ")
```

Expected output

```text
35 1 0 0
```

The values are remaining seconds. At the boundary there is no reuse time left. Lab 06 provides a place to compare reads before and after expiration. Check whether reading extends the lifetime.

## Design tradeoffs and production signals

Choose TTL per data class. Long TTLs improve reuse but raise the importance of write invalidation. Short TTLs increase source reads. Consider whether each read renews the expiry; sliding renewal can keep a busy key stale indefinitely unless you also set a maximum age. Track serve age and expirations separately from memory evictions.

## Practice

A value was copied from a 20-second-lagging replica and cached for 60 seconds. Is the oldest observed value necessarily just 60 seconds old?

<details>
<summary>Worked answer</summary>

No. It can be about 80 seconds behind a relevant update, given the example lag and no other limits. Measure source version or age when the freshness promise matters.

</details>

## Interview scenario

What if the source is unavailable at expiry?

<details>
<summary>Worked answer</summary>

For a public poster allow bounded stale reuse if policy permits. For a changed screening time show uncertainty and retry with backoff. Never extend the authoritative hold simply because a copy survived.

</details>

## What to remember

Measure age from the source and budget every layer’s contribution.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://redis.io/docs/latest/commands/expire/)
