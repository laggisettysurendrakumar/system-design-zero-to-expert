# Cache Avalanche

[Previous lesson](19-cache-penetration.md) · [Module index](README.md) · [Next lesson](21-hot-keys.md)

## What it means

A **cache avalanche** happens when many cached values become unavailable around the same time, driving a surge to their source. Causes include synchronized expiry, bulk invalidation, or a cache outage. A stampede can occur around one key; an avalanche affects many keys or a shared cache.

## Why it matters

A source sized for warm-cache traffic may not survive cold-cache traffic. If timeouts and retries increase load, a temporary miss wave can become a wider outage.

## Everyday analogy

If a theatre replaces every printed sign at opening time, the office suddenly has to take questions for every show. Staggering planned changes helps, but if the counter itself closes, a fallback plan is still needed.

## Follow a booking request

1. Identify which reads may fall back to the source and put a cap on their combined concurrency or rate.
2. Stagger expiry and use targeted invalidation rather than clearing all entries for a small update.
3. After losing a cache node or fleet, recover gradually. Refresh only the valuable keys first, and let optional features degrade.
4. Measure source saturation and retry behavior while running a controlled cold-cache drill.

## Worked example

A site has 4,000 cached reads/s and normally a 95% hit rate, so about 200/s reach the origin under a simple one-read-per-miss model. At 50% hits, origin demand is roughly 2,000/s, ten times normal. If it can handle only 500/s, jitter alone cannot solve a full cache outage.

## Design tradeoffs and production signals

Use expiry variation, bounded refresh, and load shedding together. A cache cluster alone does not guarantee a healthy fallback. Monitor distinct keys missing, fleet hit rates, refill rate, queue age, and source errors. Protect critical booking traffic separately from catalog refills.

## Practice

You staggered all TTLs and restarted the entire cache cluster; misses still overwhelm the origin. Why?

<details>
<summary>Worked answer</summary>

Staggering prevents simultaneous time expiry, not the disappearance of stored entries after restart. Use gradual recovery, protect origin admission, and consider an independent cache or bounded stale fallback for appropriate reads.

</details>

[Primary reading](https://sre.google/sre-book/addressing-cascading-failures/)
