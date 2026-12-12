# Cache Avalanche

[Previous lesson](19-cache-penetration.md) · [Module index](README.md) · [Next lesson](21-hot-keys.md)

**Before you start.** Know that many entries can share an expiry time.

**Learning objective.** Size a recovery budget for many distinct misses arriving together.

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

## Decision walkthrough — Many keys expire

The cinema imports 1,000 show summaries at noon with the same expiry. At the next boundary each is requested. Combining callers per show can still leave 1,000 different source loads. If the database has 100 spare loads per second, at least ten seconds are needed to refill them all. Give checkout priority and serve eligible public summaries within a bounded stale period. Restore the most requested entries first.

```mermaid
flowchart TD
  A["Many keys expire"] --> B{"Origin budget available?"}
  B -->|Yes| C["Start bounded refresh"]
  B -->|No| D["Check stale policy"]
  D --> E{"Safe copy and later slot available?"}
  E -->|Yes| C
  E -->|No| F["Decline optional request"]
```

**A second domain.** A news site republishes 1,000 regional pages. Spreading refreshes across 20 seconds averages 50 per second. Random spreading can still produce peaks. A hard concurrency limit protects the origin during a complete cache outage.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
from collections import Counter
for width in [1,20]:
    slots = Counter(i%width for i in range(1000))
    print(max(slots.values()),end=" ")
```

Expected output

```text
1000 50
```

This deterministic schedule balances exactly. Real random jitter varies. Use earlier refresh slots if adding delay would exceed the freshness target. Lab 07 handles repeated callers for one key. Repeat its reasoning across distinct keys.

## Design tradeoffs and production signals

Use expiry variation, bounded refresh, and load shedding together. A cache cluster alone does not guarantee a healthy fallback. Monitor distinct keys missing, fleet hit rates, refill rate, queue age, and source errors. Protect critical booking traffic separately from catalog refills.

## Practice

You staggered all TTLs and restarted the entire cache cluster; misses still overwhelm the origin. Why?

<details>
<summary>Worked answer</summary>

Staggering prevents simultaneous time expiry, not the disappearance of stored entries after restart. Use gradual recovery, protect origin admission, and consider an independent cache or bounded stale fallback for appropriate reads.

</details>

## Interview scenario

Would random expiry help after the entire cache is lost?

<details>
<summary>Worked answer</summary>

All keys are immediately absent. Enforce a source budget, prioritize critical traffic and refill gradually. Resume ordinary expiry policies after recovery.

</details>

## What to remember

One refresh per key can still overwhelm the database. Control the combined rate across keys.

## Further reading and practice

[C# lab — cache stampede](../hands-on-labs/csharp/07-cache-stampede/README.md)

[Primary reading](https://sre.google/sre-book/addressing-cascading-failures/)
