# Query optimization

[Previous lesson](22-database-connection-pooling.md) · [Module index](README.md) · [Next lesson](24-backup-and-recovery.md)

## What it means

**Query optimization** is improving how the database finds and returns the data an operation needs. A **query plan** shows steps such as scanning, filtering, joining or sorting. Improvement starts with measuring the real query, not by assuming that the engine must use an index.

## Why it matters

A slow reservation-list query can hold connections, use disk, and delay unrelated bookings. Identifying which step handles too much data gives you a better fix than merely adding servers or increasing timeouts.

## Everyday analogy

A shop can look up a receipt by opening every box or using a filing index. If you need one receipt, indexing helps; if you need nearly every receipt, walking every shelf once might be better. Database planners estimate these costs but can misjudge if their data assumptions are stale.

## Follow a booking request

1. Collect the exact booking query shape and realistic parameters. Separate database time from pool wait, network time, and response serialization.
2. Inspect its plan and row estimates. In PostgreSQL, `EXPLAIN ANALYZE` really executes the statement; use a safe environment or a read-only statement when inspecting actual execution.
3. Check large intermediate results, repeated work, missing filters, sort costs and estimates that differ substantially from actual rows.
4. Change one thing, such as a composite index, fetching fewer columns, or replacing many small reads with a bounded batch. Re-measure correctness, latency, and write costs.

## Worked example

An endpoint displays the latest 20 bookings but fetches 10,000 and sorts them in application memory. Push the tenant filter, sort, and limit into the database, specify an ordering tie-breaker, and test a matching index. If the query still scans many rows because the filter selects most of them, compare its plan rather than forcing the index by default.

## Design tradeoffs and production signals

Tune the queries consuming the most total resources or hurting user deadlines, not just the single slowest query. Test representative data and parameter skew. Track rows scanned versus returned, physical reads, execution time, lock wait, and 95th-percentile latency before and after. An index can fix one query and hurt writes; keep changes that improve the overall workload.

## Practice

The planner expects 20 rows, but a popular event returns 200,000. What does this tell you?

<details>
<summary>Worked answer</summary>

The planner's estimate misses an important distribution. Check statistics, correlated filters and the real parameters. Compare plans for popular and ordinary events before applying a single plan or index to both.

</details>

[Primary reading](https://www.postgresql.org/docs/current/using-explain.html)
