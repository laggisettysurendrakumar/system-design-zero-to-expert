# Cache Stampede

[Previous lesson](17-distributed-caching.md) · [Module index](README.md) · [Next lesson](19-cache-penetration.md)

## What it means

A **cache stampede** happens when many callers see the same popular key missing or expired and try to rebuild it simultaneously. **Request coalescing** means sharing one ongoing load among callers that need the same value.

## Why it matters

One expensive read might be fine. Hundreds of identical reads at the same moment can overload the origin, stretch latency, and trigger more timeouts. The cache can make ordinary traffic fast while hiding this failure path.

## Everyday analogy

A timetable disappears from the reception desk. If every visitor calls the office independently, the phone lines jam. The clerk can request one fresh copy and tell the others it is on its way.

## Follow a booking request

1. An event page entry expires during a launch. The first miss starts a bounded source fetch.
2. Other requests for the same key join that operation instead of launching their own; each caller has its own wait deadline.
3. If allowed, serve a bounded stale public copy while the source refreshes. Do not use stale data to confirm reservations.
4. After a failed fill, retry under backoff and origin limits. If coordination spans instances, account for lease expiry, duplicate loaders and delayed writes.

## Worked example

Five hundred readers arrive during an 80 ms miss. Without coalescing there can be 500 source calls. If 10 independent app instances each coalesce locally and callers are spread across them, there may still be up to 10 source calls. Shared coordination can reduce that further, but adds failure modes you should measure.

## Design tradeoffs and production signals

Use per-key coalescing or refresh ahead for reused costly values. Do not let a stuck loader block indefinitely. Keep freshness and cancellation semantics explicit, and monitor concurrent fills, waiter time, source peak rate and shared-fill errors. Stagger expiry for many keys; that addresses a related but different problem.

## Practice

Will randomizing the TTL of one hot key prevent all requests that see it expire from starting their own fill?

<details>
<summary>Worked answer</summary>

No. It changes when that key expires, but callers can still pile onto the same miss. Use coalescing, early refresh, or permitted stale reuse for this per-key problem.

</details>

[Primary reading](https://redis.io/docs/latest/develop/use/patterns/distributed-locks/)
