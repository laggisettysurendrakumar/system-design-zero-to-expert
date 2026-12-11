# Cache Eviction

[Previous lesson](10-write-back.md) · [Module index](README.md) · [Next lesson](12-lru-lfu-and-fifo.md)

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

## Design tradeoffs and production signals

Treat memory sizing, entry size, admission and eviction as separate controls. A no-eviction policy may reject cache writes instead of dropping data; that still needs a fallback. Observe eviction rate, newly cold keys, how many bytes leave, and source read bursts; a high eviction count alone may be harmless for low-value keys.

## Practice

A key disappears before its five-minute TTL ends. Does that prove the TTL mechanism is broken?

<details>
<summary>Worked answer</summary>

No. Memory pressure can evict a fresh key, and source changes can invalidate it early. Look at cache events or counters to distinguish why it disappeared.

</details>

[Primary reading](https://redis.io/docs/latest/develop/reference/eviction/)
