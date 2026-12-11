# Hot Keys

[Previous lesson](20-cache-avalanche.md) · [Module index](README.md) · [Next lesson](22-cache-consistency.md)

## What it means

A **hot key** receives far more requests than other keys. Even if keys are spread evenly across machines by count, the node holding that one value can still saturate on network, CPU, or memory bandwidth.

## Why it matters

During a launch, nearly everyone opens the same event. More total cache capacity may not help if all requests for that event are still routed to one machine. Detect skew before it slows otherwise unrelated requests.

## Everyday analogy

A library has many service desks, but everyone wants the same workbook at one desk. Adding another desk only helps if copies or reservations are handled there too. Extra copies must not become multiple official originals.

## Follow a booking request

1. Compare request rates for popular event summaries and the cache nodes serving them.
2. For public, safely stale reads, consider local copies, replicas or edge caching to spread fan-out.
3. For a large value, return only what the reader needs or separate stable and changing portions. Do not split keys so blindly that each request must fetch every shard.
4. Keep authoritative seat writes coordinated; duplicating the read value is not permission to make multiple independent booking decisions.

## Worked example

One event gets 30,000 reads/s and its cache node can safely serve 12,000/s. If three comparable read copies each get about one-third, the average is 10,000/s per copy, leaving limited headroom. Traffic may be uneven, and cache fill and freshness still need protection.

## Design tradeoffs and production signals

For read-heavy hot keys, replicate or cache closer to callers when staleness permits. For a hot write counter, partition and aggregate only if its semantics allow it. Track per-key rates safely, top-node load, response size and cross-zone traffic. Sample high-cardinality metrics so the monitoring system is not the next bottleneck.

## Practice

Your eight cache nodes each hold a similar number of keys. One reports timeouts while the others are healthy. Why check request distribution instead of key count?

<details>
<summary>Worked answer</summary>

A few popular or large keys can make that node handle much more traffic regardless of the number of stored keys. Measure bytes and service time as well as requests, then select a fix that fits those keys.

</details>

[Primary reading](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/bp-partition-key-design.html)
