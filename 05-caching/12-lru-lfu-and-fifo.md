# LRU, LFU and FIFO

[Previous lesson](11-cache-eviction.md) · [Module index](README.md) · [Next lesson](13-time-to-live.md)

## What it means

**Least recently used (LRU)** evicts the entry that has gone longest without being accessed. **Least frequently used (LFU)** prefers to remove entries with the lowest access frequency, often with decay so old popularity fades. **First in, first out (FIFO)** evicts the entry inserted earliest, irrespective of hits.

## Why it matters

Different workloads have different definitions of a valuable entry. A recently popular event might deserve a spot even if it was quiet last week. An old, repeatedly accessed reference item should not necessarily be removed just because it arrived first.

## Everyday analogy

Imagine three seats for papers on a desk. LRU throws out the paper touched longest ago. LFU throws out the least used paper. FIFO throws out the oldest arrival. Real cache systems may approximate the ranking rather than perfectly tracking every access.

## Follow a booking request

1. Store event cards A, B, C in that insertion order. A was read 100 times in the past, C five times, and B once.
2. The last read times, oldest to newest, are C, A, B.
3. When D must be admitted, ideal LRU chooses C, LFU chooses B given those raw counts, and FIFO chooses A.
4. Replay representative traffic rather than choosing from this toy example. Real LFU may decay counts and break ties by another rule; some implementations sample candidates.

## Worked example

A one-off export touches 1,000 distinct items while the cache fits 100. Plain LRU can evict nearly all established hot items because export entries are newer. Blocking one-time scan entries from admission, or using a policy that better preserves frequently reused entries, can protect normal checkout reads.

## Design tradeoffs and production signals

LRU adapts to changing recency, LFU can preserve sustained popularity, and FIFO is predictable with little tracking. Policy labels alone don't predict hit rate. Compare hit ratio, storage size, source latency during cold periods and implementation overhead using real traces. Use lifetime and invalidation rules for staleness regardless of eviction choice.

## Practice

An old venue seating diagram gets constant reads. Which simple policy might remove it simply because it was inserted first?

<details>
<summary>Worked answer</summary>

FIFO. LRU and LFU are likely to keep it if it is frequently and recently read, though exact behavior depends on approximations and on what other entries are competing for space.

</details>

[Primary reading](https://redis.io/docs/latest/develop/reference/eviction/)
