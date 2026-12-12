# Write-Around

[Previous lesson](08-write-through.md) · [Module index](README.md) · [Next lesson](10-write-back.md)

**Before you start.** Know how a missing value is loaded on demand.

**Learning objective.** Identify writes that should skip cache population without leaving stale entries.

## What it means

With **write-around caching**, writes go to the authoritative store without inserting the new value into the cache. A later read can warm the cache. If an older copy already exists, remove or otherwise invalidate it when freshness requires it.

## Why it matters

Some writes are rarely read. Filling the cache on every change can evict popular data and waste memory. Letting actual reads decide what gets cached can protect the useful working set, though the first read costs more.

## Everyday analogy

A cinema keeps only popular show leaflets at the counter. When a little-used show changes, staff update the official schedule without printing a fresh stack. They still remove any outdated sheets already on the counter.

## Follow a booking request

1. Write a low-traffic event edit into the database.
2. Do not fill the cache on that write. If the old event is cached, invalidate it after committing, subject to your ordering rules.
3. The first later reader misses and loads the data, or intentionally reads it uncached if the route is never worth storing.
4. Monitor whether reads routinely follow these writes; if so, the policy may cause repeated cold misses.

## Worked example

A bulk import changes 100,000 event metadata records, but only 1,000 get viewed that day. Populating every cache entry consumes memory for up to 99,000 unread values; write-around avoids that fill. For a headline event with immediate read traffic, prewarming a bounded subset may still make sense.

## Decision walkthrough — Save catalog edit

The cinema imports 10,000 future shows. Only 200 are opened this week. Eagerly filling every summary would create 9,800 unused entries. Write the import to the source and let the first reader populate popular items. When an existing show changes, invalidate any cached older version. Skipping a new fill does not remove an old value. Replay failed invalidations and monitor their age.

```mermaid
flowchart TD
  A["Save catalog edit"] --> B{"Old copy absent?"}
  B -->|Yes| C["Leave cold for first read"]
  B -->|No| D["Invalidate previous copy"]
  D --> E{"Invalidation confirmed?"}
  E -->|Yes| C
  E -->|No| F["Retry and bypass stale copy"]
```

**A second domain.** An archive receives thousands of scanned documents. Loading thumbnails only on first access saves memory, but a frequently reviewed collection may deserve prewarming before an exhibition.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
imported = set(range(10000))
opened = set(range(200))
print(len(imported-opened), len(opened)*100//len(imported))
```

Expected output

```text
9800 2
```

Only 2% of the imported keys are reused in this interval. The first read still pays the source cost. Lab 06 lets you compare the first retrieval with a repeat.

## Design tradeoffs and production signals

Use where writes rarely lead to reads or batch jobs would evict valuable entries. A missed invalidation is still a stale-read bug if the record already existed. Track first-read cost, write-to-read ratios, evictions, and origin bursts after bulk edits. Mix policies by route where behavior genuinely differs.

## Practice

If write-around bypasses the cache, why must an update sometimes touch it at all?

<details>
<summary>Worked answer</summary>

Bypassing population does not remove the old value. If readers could otherwise reuse that copy beyond the allowed freshness, invalidate it or use a version-aware bypass.

</details>

## Interview scenario

What changes if nearly every imported item is read immediately?

<details>
<summary>Worked answer</summary>

The deferred fills move a burst onto readers. Warm a measured subset gradually or choose a synchronous update path if freshness and capacity permit.

</details>

## What to remember

Skip unnecessary fills while keeping a separate plan for invalidating old copies.

## Further reading and practice

[C# lab — redis caching](../hands-on-labs/csharp/06-redis-caching/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
