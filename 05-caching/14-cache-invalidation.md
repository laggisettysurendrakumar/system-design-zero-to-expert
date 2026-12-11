# Cache Invalidation

[Previous lesson](13-time-to-live.md) · [Module index](README.md) · [Next lesson](15-redis.md)

## What it means

**Cache invalidation** makes an old copy unusable when the original data changes. You can remove a key, update it to a newer version, or change the namespace so readers stop using the old keys.

## Why it matters

Without an invalidation plan, customers can see an event after it is canceled or old seat information after an update. Removing one copy also may not remove copies in other processes, regions, or browser caches.

## Everyday analogy

When a theatre cancels a show, staff replace the signs at each entrance. Changing just the main sign leaves other entrances misleading. A sign printed before cancellation might even arrive after the replacement.

## Follow a booking request

1. Commit the authoritative event change and give it a monotonic version or generation.
2. Use a reliable update or invalidation path targeted to the necessary keys, including locale and region variants.
3. Compare cache fills against the current version if delayed work could repopulate an older snapshot. Deletion can require a retained delete marker or generation change so a late fill cannot resurrect a listing.
4. Observe propagation and verify what callers actually receive, rather than only that invalidation was issued.

## Worked example

Reader A loads version 7; writer B publishes version 8 and deletes the key; A then writes version 7. Deleting once was not enough. Reject or isolate fills from earlier generations, or use a freshness-critical path that checks the source instead of trusting the cache.

## Design tradeoffs and production signals

Use TTL for a fallback bound, not as a substitute for authoritative checks on high-impact data. Versioned keys keep different generations apart but require a trustworthy way to discover the current generation and a cleanup policy. Track invalidation lag, failed repairs, and old versions served. Test lost notifications, duplicated messages, and concurrent fills.

## Practice

Is it enough to broadcast “clear all caches” after every change?

<details>
<summary>Worked answer</summary>

It may be correct for simple stale copies, but can overwhelm the origin and still race with delayed fills. Prefer scoped invalidation, version checks where needed, and protection for the origin when keys refill.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
