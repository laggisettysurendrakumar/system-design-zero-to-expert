# LRU, LFU and FIFO

[Previous lesson](11-cache-eviction.md) · [Module index](README.md) · [Next lesson](13-time-to-live.md)

**Before you start.** Read an ordered list of cache accesses.

**Learning objective.** Predict the victim under three replacement policies and test the next request.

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

## Decision walkthrough — Admit D

The cinema’s A, B and C cards tell three different stories. A arrived first, B has the fewest historical reads and C has waited longest since a read. If the next ten visitors all request C, evicting C costs one initial miss and then nine hits assuming immediate refill and no other traffic. If the next ten request A, the insertion-order policy pays that cost instead. Replay a real trace before deciding which history matters.

```mermaid
flowchart TD
  A["Admit D"] --> B{"Free slot available?"}
  B -->|Yes| C["Store D"]
  B -->|No| D["Choose victim by configured history"]
  D --> E{"Victim removable?"}
  E -->|Yes| C
  E -->|No| F["Serve D without caching"]
```

**A second domain.** A news site’s old election result may still have a million historical views. Raw frequency can protect it for weeks while new stories compete for space. Age the counts or compare a recent window when popularity changes quickly.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
inserted = ["A","B","C"]
recent = ["C","A","B"]
hits = {"A":100,"B":1,"C":5}
print(recent[0], min(hits,key=hits.get), inserted[0])
```

Expected output

```text
C B A
```

The answers are LRU, LFU and FIFO in order. Move C to the end of the recency list after a read. A now becomes least recent. Compare this ideal policy with the behavior of a real cache before relying on an exact victim.

## Design tradeoffs and production signals

LRU adapts to changing recency, LFU can preserve sustained popularity, and FIFO is predictable with little tracking. Policy labels alone don't predict hit rate. Compare hit ratio, storage size, source latency during cold periods and implementation overhead using real traces. Use lifetime and invalidation rules for staleness regardless of eviction choice.

## Practice

An old venue seating diagram gets constant reads. Which simple policy might remove it simply because it was inserted first?

<details>
<summary>Worked answer</summary>

FIFO. LRU and LFU are likely to keep it if it is frequently and recently read, though exact behavior depends on approximations and on what other entries are competing for space.

</details>

## Interview scenario

A nightly scan reads every archived title once. How would you protect current releases?

<details>
<summary>Worked answer</summary>

Bypass admission for the scan or give it a separate budget. Measure warm-up after the scan and restore popular cards gradually if the scan has already displaced them.

</details>

## What to remember

Insertion time, last access and accumulated popularity answer different questions.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://redis.io/docs/latest/develop/reference/eviction/)
