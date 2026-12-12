# Hot Keys

[Previous lesson](20-cache-avalanche.md) · [Module index](README.md) · [Next lesson](22-cache-consistency.md)

**Before you start.** Compute a percentage of requests per second.

**Learning objective.** Diagnose why a balanced key count can mask a saturated node.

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

## Decision walkthrough — Read premiere card

A premiere card draws 6,000 of 10,000 cinema requests per second. The other 4,000 distribute evenly across four nodes. The card’s owner handles 7,000 while each peer handles 1,000. Moving unrelated keys can remove only 1,000 from that owner. For a public read-mostly summary, short-lived application copies may absorb repeated reads. Never use those independent copies to decide which buyer owns A12.

```mermaid
flowchart TD
  A["Read premiere card"] --> B{"Valid local copy?"}
  B -->|Yes| C["Answer locally"]
  B -->|No| D["Fetch shared version"]
  D --> E{"Refresh within budget?"}
  E -->|Yes| C
  E -->|No| F["Use approved stale view or defer"]
```

**A second domain.** A sports app shows a live score to millions. Replicate a small versioned scoreboard across readers and reject delayed older scores. If local copies all expire during a goal, combine refreshes and stagger expiry to protect the source.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for copies in [1,2,4]:
    peak = 1000 + 6000//copies
    print(peak,end=" ")
```

Expected output

```text
7000 4000 2500
```

The model assumes perfectly balanced hot reads across distinct nodes and 1,000 background reads per node. Additional copies cost memory and update fan-out. Use Lab 06 to identify the shared key that would need version checks.

## Design tradeoffs and production signals

For read-heavy hot keys, replicate or cache closer to callers when staleness permits. For a hot write counter, partition and aggregate only if its semantics allow it. Track per-key rates safely, top-node load, response size and cross-zone traffic. Sample high-cardinality metrics so the monitoring system is not the next bottleneck.

## Practice

Your eight cache nodes each hold a similar number of keys. One reports timeouts while the others are healthy. Why check request distribution instead of key count?

<details>
<summary>Worked answer</summary>

A few popular or large keys can make that node handle much more traffic regardless of the number of stored keys. Measure bytes and service time as well as requests, then select a fix that fits those keys.

</details>

## Interview scenario

Why might doubling the number of shards fail to fix this incident?

<details>
<summary>Worked answer</summary>

A single key still maps to one owner. Check requests and response bytes by key. Reduce repeated reads or replicate a safe representation and verify the busiest node afterward.

</details>

## What to remember

Measure the busiest key and its owner separately. Replicate only values whose update semantics you can preserve.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/bp-partition-key-design.html)
