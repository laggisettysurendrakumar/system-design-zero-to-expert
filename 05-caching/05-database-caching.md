# Database caching

[Previous lesson](04-application-caching.md) · [Module index](README.md) · [Next lesson](06-cache-aside.md)

**Before you start.** Understand that indexes and table rows occupy storage pages.

**Learning objective.** Separate a warm database page from a cached query result.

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

## Decision walkthrough — Execute lookup

A cinema query reads a customer’s latest bookings twice. The second execution may find index and data pages already in memory. It still evaluates visibility, filters rows and produces the answer. A query touching 2,000 pages of 8 KiB examines about 15.6 MiB even when storage reads are zero. Improve the access path if CPU remains high. After restart, ramp reporting traffic gradually so cold reads do not swamp checkout.

```mermaid
flowchart TD
  A["Execute lookup"] --> B{"Page in buffer?"}
  B -->|Yes| C["Examine visible rows"]
  B -->|No| D["Request storage page"]
  D --> E{"Read succeeds?"}
  E -->|Yes| C
  E -->|No| F["Report query failure"]
```

**A second domain.** A school generates class reports in sequence. Reusing nearby pages helps until a full historical export displaces them. Schedule exports separately and compare the next interactive report’s read counts.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
pages = set()
for query in [[1,2,3],[1,2,3],[2,4]]:
    print(len(set(query)-pages), end=" ")
    pages.update(query)
```

Expected output

```text
3 0 1
```

The output counts newly touched pages in an unlimited buffer. It does not measure physical disk operations because the operating system may cache data too. Inspect the PostgreSQL plan in Lab 08.

## Design tradeoffs and production signals

Choose memory settings as part of the entire host budget, including other processes and database work areas. Buffer statistics vary by engine and may not distinguish OS hits from true disk reads. Track reads, plans and their actual work, lock waits, memory pressure, and latency after restart. Treat cached pages as transient copies, not backups.

## Practice

A dashboard shows almost all buffer hits, but the database CPU is near its limit. What does that suggest?

<details>
<summary>Worked answer</summary>

Queries may be doing substantial in-memory work, such as scans, sorting or joins. Inspect representative plans and CPU consumption before assuming the fix is more cache memory.

</details>

## Interview scenario

A query has 99% page hits across 100,000 touches. Is it cheap?

<details>
<summary>Worked answer</summary>

It still has 1,000 buffer misses and substantial CPU work. Compare total pages, rows filtered and elapsed time with a more selective index.

</details>

## What to remember

Count work done on hits as well as storage reads on misses.

## Further reading and practice

[C# lab — postgres indexing](../hands-on-labs/csharp/08-postgres-indexing/README.md)

[Primary reading](https://www.postgresql.org/docs/current/runtime-config-resource.html)
