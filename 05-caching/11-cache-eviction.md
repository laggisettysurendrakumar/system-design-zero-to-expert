# Cache Eviction

[Previous lesson](10-write-back.md) · [Module index](README.md) · [Next lesson](12-lru-lfu-and-fifo.md)

**Before you start.** Know how to add object sizes in bytes.

**Learning objective.** Distinguish memory pressure from expiration and decide when to skip a large entry.

## What it means

**Eviction** removes cache entries to make room or respect a capacity policy. **Expiration** means an entry has become too old under a time rule. **Invalidation** says a copy is no longer valid, often because the source changed. They are different reasons for losing a usable hit.

## Why it matters

A cache cannot hold everything. What it removes determines whether common requests stay fast, and whether a wave of less useful data pushes out important entries. A removal policy is not a freshness rule.

## Everyday analogy

A cinema counter has space for 20 flyers. Staff may throw away one to make room, throw away a flyer after its date passes, or remove it because the show was canceled. The empty slot looks the same, but the reason for removal determines what happens next.

## Follow a booking request

1. Limit cache usage by a meaningful budget such as bytes. A large poster result and a small event summary need not cost the same.
2. Pick a removal policy that matches the access pattern. Protect critical keys from unrelated scan traffic through admission rules or separate pools where appropriate.
3. On a lost hit, reload only from an appropriate source. If a record was deleted, honor its deletion rather than recreating it from a stale replica.
4. Instrument why keys disappeared: evicted, expired, invalidated, or failed lookup.

## Worked example

A 100 MB cache holds 95 MB of popular summaries. A one-time batch loads 50 MB of rarely accessed previews. If all are admitted, about 45 MB of existing content may have to leave under the simple payload budget, even though the batch items won't be reused. Limit or bypass admission for that scan.

## Decision walkthrough — Admit seat map

A cinema has a 100 MB cache containing 90 MB of small event cards. A 35 MB seat map needs another 25 MB of space. Removing one card will barely help if cards average 50 kB. At least 500 such cards must leave. If those cards serve repeated requests while the map serves one visitor, declining the map may save more database work. Monitor evictions together with the rate of subsequent source loads.

```mermaid
flowchart TD
  A["Admit seat map"] --> B{"Enough free bytes?"}
  B -->|Yes| C["Store map"]
  B -->|No| D["Estimate reclaimable cold bytes"]
  D --> E{"Enough without losing hot entries?"}
  E -->|Yes| C
  E -->|No| F["Bypass cache"]
```

**A second domain.** A photo editor keeps previews in memory. One full-resolution export can displace hundreds of useful thumbnails. Stream the export directly and rebuild missing previews gradually when the editor reopens.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
budget, used = 100, 90
for size in [5,35,120]:
    print(max(0,used+size-budget) if size<=budget else "skip", end=" ")
```

Expected output

```text
0 25 skip
```

Each candidate starts with the same 90 MB in use. The last cannot fit even after clearing everything. In Lab 06 observe how a missing entry triggers source work. A real budget must include keys and allocator overhead.

## Design tradeoffs and production signals

Treat memory sizing, entry size, admission and eviction as separate controls. A no-eviction policy may reject cache writes instead of dropping data; that still needs a fallback. Observe eviction rate, newly cold keys, how many bytes leave, and source read bursts; a high eviction count alone may be harmless for low-value keys.

## Practice

A key disappears before its five-minute TTL ends. Does that prove the TTL mechanism is broken?

<details>
<summary>Worked answer</summary>

No. Memory pressure can evict a fresh key, and source changes can invalidate it early. Look at cache events or counters to distinguish why it disappeared.

</details>

## Interview scenario

Evictions rise but the hit rate stays high. Is this an incident?

<details>
<summary>Worked answer</summary>

Compare origin time and bytes fetched per miss. Cheap one-use values may be leaving harmlessly, while losing a few expensive entries can dominate latency. Trace the evicted class before increasing memory.

</details>

## What to remember

Budget bytes and measure the cost of rebuilding what leaves.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://redis.io/docs/latest/develop/reference/eviction/)
