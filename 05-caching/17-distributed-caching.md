# Distributed Caching

[Previous lesson](16-memcached.md) · [Module index](README.md) · [Next lesson](18-cache-stampede.md)

**Before you start.** Know that separate processes can hold different copies.

**Learning objective.** Predict which keys move when the cache pool changes.

## What it means

A **distributed cache** spreads cached data across multiple nodes and makes it accessible to several applications or machines. The system decides who owns each key, what copies also exist, and what happens when membership changes.

## Why it matters

A distributed cache can share data across app instances and hold more than one cache machine. Extra nodes introduce network failures, transitions and uneven traffic. More machines do not automatically fix one overwhelmingly popular key.

## Everyday analogy

A theatre chain puts folders in several branches, with a directory telling each clerk where to look. A moved folder requires updating the directory. If every guest asks for the same one, adding a different branch does not help unless the copy or routing design changes.

## Follow a booking request

1. Map event summary keys to cache nodes using a chosen routing method. Keep the same mapping version across app instances where possible.
2. Decide what replication or a local front cache provides. A replica read may be stale; a front cache needs its own lifetime and invalidation policy.
3. Model one node failure. Previously warm keys may become misses during remapping or reloading.
4. Keep a bounded fallback and monitor both cache and origin. Treat app-to-cache timeouts separately from ordinary misses.

## Worked example

Eight nodes evenly hold keys and one goes offline. Roughly one-eighth of keys may need a refill if the mapping preserves the others, but a quarter of requests could be affected if it hosted several popular shows. Measure traffic-weighted impact rather than treating all keys as equal.

## Decision walkthrough — Read event summary

The cinema adds a fourth cache node. One API worker still uses the old routing table and another uses the new table. A schedule update reaches only the new owner. A buyer switching workers can see yesterday’s show time. Publish a versioned membership map, expire obsolete entries and require a minimum catalog version during the change. If a node disappears, cap source reads while replacement owners warm.

```mermaid
flowchart TD
  A["Read event summary"] --> B{"Current owner has valid copy?"}
  B -->|Yes| C["Return current copy"]
  B -->|No| D["Refresh routing map and fetch"]
  D --> E{"Current generation found?"}
  E -->|Yes| C
  E -->|No| F["Bound source fallback"]
```

**A second domain.** A photo platform stores resized images across machines. Losing a quarter of evenly distributed keys may cost far more than a quarter of requests when a popular album lives there. Measure traffic weighted by key popularity.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for size in [3,4]:
    print([k%size for k in range(6)], end=" ")
```

Expected output

```text
[0, 1, 2, 0, 1, 2] [0, 1, 2, 3, 0, 1]
```

Three of six example keys move. This remainder mapping illustrates remapping cost. Actual clients may use consistent hashing or a slot directory. Lab 06 supplies a single-store baseline for measuring miss cost.

## Design tradeoffs and production signals

Use a distributed cache for shared reuse, more capacity, or a deliberate availability design. Keep local-only caching where cross-instance reuse is low. Budget network tail latency, failure handling and reshuffling. Track per-node traffic, hit rates, replication lag, and origin pressure after topology changes.

## Practice

A small cache-node outage makes origin read rates double. What should you investigate first?

<details>
<summary>Worked answer</summary>

Look for uneven hot-key placement, unexpected key remapping, and many simultaneous fills after misses. Combine the evidence before buying more cache nodes; the fallback path may be the urgent bottleneck.

</details>

## Interview scenario

If one of four nodes fails, what happens to load on the survivors?

<details>
<summary>Worked answer</summary>

With uniform redistribution and unchanged demand, each share rises from one quarter to one third, a 33% relative increase before cold misses. Leave capacity for both effects.

</details>

## What to remember

Keep routing versions observable and treat membership changes as cold-cache events.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
