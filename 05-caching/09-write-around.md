# Write-Around

[Previous lesson](08-write-through.md) · [Module index](README.md) · [Next lesson](10-write-back.md)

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

## Design tradeoffs and production signals

Use where writes rarely lead to reads or batch jobs would evict valuable entries. A missed invalidation is still a stale-read bug if the record already existed. Track first-read cost, write-to-read ratios, evictions, and origin bursts after bulk edits. Mix policies by route where behavior genuinely differs.

## Practice

If write-around bypasses the cache, why must an update sometimes touch it at all?

<details>
<summary>Worked answer</summary>

Bypassing population does not remove the old value. If readers could otherwise reuse that copy beyond the allowed freshness, invalidate it or use a version-aware bypass.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cache-aside)
