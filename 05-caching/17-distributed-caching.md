# Distributed Caching

[Previous lesson](16-memcached.md) · [Module index](README.md) · [Next lesson](18-cache-stampede.md)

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

## Design tradeoffs and production signals

Use a distributed cache for shared reuse, more capacity, or a deliberate availability design. Keep local-only caching where cross-instance reuse is low. Budget network tail latency, failure handling and reshuffling. Track per-node traffic, hit rates, replication lag, and origin pressure after topology changes.

## Practice

A small cache-node outage makes origin read rates double. What should you investigate first?

<details>
<summary>Worked answer</summary>

Look for uneven hot-key placement, unexpected key remapping, and many simultaneous fills after misses. Combine the evidence before buying more cache nodes; the fallback path may be the urgent bottleneck.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/best-practices/caching)
