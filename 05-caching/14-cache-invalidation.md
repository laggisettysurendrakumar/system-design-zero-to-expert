# Cache Invalidation

[Previous lesson](13-time-to-live.md) · [Module index](README.md) · [Next lesson](15-redis.md)

**Before you start.** Understand a committed edit and a delayed message.

**Learning objective.** Prevent a slow reader from restoring content after invalidation.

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

## Decision walkthrough — Publish fetched summary

A worker reads cinema room 2 at version 7. An editor moves the show to room 4 at version 8, then invalidates the summary. The worker finally writes its old room into the empty key. Deletion alone has erased the evidence needed to reject it. Retain a minimum acceptable version and compare during publication in a single atomic operation. If invalidation delivery stalls, bypass the stale entry for the editor and replay the durable event.

```mermaid
flowchart TD
  A["Publish fetched summary"] --> B{"Version meets minimum?"}
  B -->|Yes| C["Install summary"]
  B -->|No| D["Discard old fetch"]
  D --> E{"Reload meets minimum?"}
  E -->|Yes| C
  E -->|No| F["Keep entry absent"]
```

**A second domain.** A retailer corrects a product description across 12 language variants. One generation change can retire all 12 keys logically, but the first reads still have to rebuild them. Spread regeneration rather than fetching all variants at once.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
minimum = 7
installed = 0
for event in [8,7,9,8]:
    minimum = max(minimum,event)
    if event >= minimum:
        installed = event
    print(installed,end=" ")
```

Expected output

```text
8 8 9 9
```

An older delivery cannot move the installed version backward. Here each event contains the whole value. With invalidation-only messages, advance the minimum and fetch the actual data separately. Lab 14 shows how to persist delivery intent alongside an edit.

## Design tradeoffs and production signals

Use TTL for a fallback bound, not as a substitute for authoritative checks on high-impact data. Versioned keys keep different generations apart but require a trustworthy way to discover the current generation and a cleanup policy. Track invalidation lag, failed repairs, and old versions served. Test lost notifications, duplicated messages, and concurrent fills.

## Practice

Is it enough to broadcast “clear all caches” after every change?

<details>
<summary>Worked answer</summary>

It may be correct for simple stale copies, but can overwhelm the origin and still race with delayed fills. Prefer scoped invalidation, version checks where needed, and protection for the origin when keys refill.

</details>

## Interview scenario

Why invalidate after commit instead of only before it?

<details>
<summary>Worked answer</summary>

Before commit a reader can refill from the old database state. Persist an invalidation with the change and guard late fills as well. Monitor the oldest undelivered invalidation.

</details>

## What to remember

Preserve enough version information to recognize work that started before the edit.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
