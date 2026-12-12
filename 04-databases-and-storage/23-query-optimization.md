# Query optimization

[Previous lesson](22-database-connection-pooling.md) · [Module index](README.md) · [Next lesson](24-backup-and-recovery.md)

**Before you start.** Read a filter and an ordering clause.

**Learning objective.** Compare work performed before and after changing a query without changing its answer.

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

## Decision walkthrough — Compare query plans

The cinema needs the newest two bookings for customer 7. Taking the newest two globally before filtering can omit valid rows. First establish the expected ordered IDs, including a tie-breaker. Then inspect whether an index starting with customer and descending time lets the engine stop early. If estimates differ sharply from actual rows, inspect skew and statistics. Roll back a change that speeds up typical customers but breaks large accounts.

```mermaid
flowchart TD
  A["Compare query plans"] --> B{"Same ordered results?"}
  B -->|Yes| C["Measure reads and latency"]
  B -->|No| D["Restore filter before limit"]
  D --> E{"Results now agree?"}
  E -->|Yes| C
  E -->|No| F["Reject rewrite"]
```

**A second domain.** An online store loads 50 orders and then queries each address separately. At 4 ms per sequential trip, 51 trips cost 204 ms in round trips alone. A batched second query reduces that component to 8 ms, but measure transferred bytes too.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
rows = [(5,8),(4,7),(3,8),(2,7)]
print([i for i,c in rows[:2] if c==7], [i for i,c in rows if c==7][:2])
```

Expected output

```text
[4] [4, 2]
```

IDs are already newest first. Applying the limit too soon loses booking 2. Lab 08 measures the physical plan after this logical correctness check.

## Design tradeoffs and production signals

Tune the queries consuming the most total resources or hurting user deadlines, not just the single slowest query. Test representative data and parameter skew. Track rows scanned versus returned, physical reads, execution time, lock wait, and 95th-percentile latency before and after. An index can fix one query and hurt writes; keep changes that improve the overall workload.

## Practice

The planner expects 20 rows, but a popular event returns 200,000. What does this tell you?

<details>
<summary>Worked answer</summary>

The planner's estimate misses an important distribution. Check statistics, correlated filters and the real parameters. Compare plans for popular and ordinary events before applying a single plan or index to both.

</details>

## Interview scenario

A query runs in 8 ms but the page takes 300 ms. Should you add another index?

<details>
<summary>Worked answer</summary>

Trace the remaining 292 ms through pool waits, repeated calls, network and serialization. Even eliminating the query would save only 8 ms if it runs once.

</details>

## What to remember

Verify result equivalence first. Optimize the dominant measured cost.

## Further reading and practice

[C# lab — postgres indexing](../hands-on-labs/csharp/08-postgres-indexing/README.md)

[Primary reading](https://www.postgresql.org/docs/current/using-explain.html)
