# Database caching

[Previous lesson](04-application-caching.md) · [Module index](README.md) · [Next lesson](06-cache-aside.md)

## What it means

**Database caching** can refer to several features inside or near a database. A **buffer cache** holds frequently used storage pages in memory. A **plan cache**, where supported, keeps a query's execution strategy. Neither is automatically a reusable copy of the final query result.

## Why it matters

A page cached in memory saves physical storage reads. A saved plan can avoid repeated planning work. Even with warm pages or a reused strategy, a poorly shaped query may still scan too much data or wait for locks.

## Everyday analogy

A cook keeps common ingredients on the counter (cached pages) and reuses a recipe (a plan). They still have to make each meal. A ready-made meal would be a result cache, a different thing with different freshness rules.

## Follow a booking request

1. The booking query requests recent holds for one event.
2. A suitable plan locates matching index and table pages. Some pages may already be in database buffers or in the operating system's filesystem cache.
3. The engine still checks visibility, applies filters, and forms the result. It may wait for locks even if no disk read is required.
4. Compare a warm test with a cold or restarted instance in a controlled environment. Do not flush production caches just to run a benchmark.

## Worked example

A query examines 500,000 rows in memory and takes 300 ms. A high buffer hit rate does not make it efficient. A selective index or better query shape might reduce the work to dozens of rows. Measure logical page accesses, actual rows, and physical reads separately when your engine exposes them.

## Design tradeoffs and production signals

Choose memory settings as part of the entire host budget, including other processes and database work areas. Buffer statistics vary by engine and may not distinguish OS hits from true disk reads. Track reads, plans and their actual work, lock waits, memory pressure, and latency after restart. Treat cached pages as transient copies, not backups.

## Practice

A dashboard shows almost all buffer hits, but the database CPU is near its limit. What does that suggest?

<details>
<summary>Worked answer</summary>

Queries may be doing substantial in-memory work, such as scans, sorting or joins. Inspect representative plans and CPU consumption before assuming the fix is more cache memory.

</details>

[Primary reading](https://www.postgresql.org/docs/current/runtime-config-resource.html)
