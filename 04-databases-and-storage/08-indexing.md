# Indexing

[Previous lesson](07-data-modeling.md) · [Module index](README.md) · [Next lesson](09-b-tree-and-lsm-tree.md)

**Before you start.** Understand filtering and descending sort order.

**Learning objective.** Design a composite index and verify that optimization preserves the result.

## What it means

An **index** is an extra lookup structure a database maintains to find or order selected rows without scanning the entire table. A **composite index** uses several columns together. Its column order affects which queries it can serve efficiently.

## Why it matters

A booking service might repeatedly ask, “Show me this customer's recent reservations.” Scanning every customer's bookings is wasteful when the answer is small. An index can reduce the work, but rows also cost more to insert, update, or delete when indexes must be maintained.

## Everyday analogy

A textbook index points you to relevant pages. An index sorted by surname and then first name is easy to use if you know the surname, but not necessarily if you only know the first name. Database planners can use other strategies, so treat this as an intuition, not a universal rule.

## Follow a booking request

1. Write the actual query: filter by `customer_id`, sort by `booked_at` descending, and take 20 rows.
2. Consider a B-tree index beginning with customer ID and then booking time. Include a stable tie-breaker in sorting and pagination when timestamps can match.
3. Inspect the query plan and rows examined on representative data. A full scan may still be a sensible choice when a query reads most of the table.
4. Measure changes to write latency and storage. Avoid redundant indexes unless a distinct, demonstrated query needs them.

## Worked example

A table has one million rows and a typical customer has 40 bookings. The target is the most recent 20. An index with matching key order can let the database find the customer's slice and stop early; sorting and filtering a table scan would process much more. Actual reads depend on the engine, visibility rules, and query plan.

## Which booking comes first when timestamps tie?

Two cinema tickets were booked at precisely the same recorded second. Ordering by time alone leaves their relative position unspecified. Add booking ID descending as a deterministic tie-breaker. Place customer ID first in the index to group one customer’s entries, followed by booking time and ID in the requested order.

With one million rows and 40 belonging to this customer, only 0.004% match. The ordered index can seek to that customer and read the first 20 matching entries. Fetching additional fields may still require table reads. An index entry averaging 48 bytes costs roughly 48 MB for a million rows before spare space and maintenance overhead. Every insert must maintain that extra structure.

If a new index slows the checkout path, compare write latency and storage before and after deployment. Check whether other queries depend on the index before removing it. Restore the previous plan where practical and retest against customers with unusually long histories.

**Delivery tracking.** An index starting with parcel ID and scan time helps show the latest scan for one parcel. A depot manager asking for all late parcels across the city has a different filter. Measure that query separately before adding another index.

```mermaid
flowchart TD
A[Capture query and result] --> B[Inspect baseline plan]
B --> C[Build candidate index]
C --> D{Same ordered IDs?}
D -->|No| E[Fix ordering or query]
D -->|Yes| F[Compare reads and write cost]
F --> G{Worth the overhead?}
G -->|Yes| H[Monitor in production]
G -->|No| I[Revisit index design]
```

## Experiment — Check the result before trusting a faster plan

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
import sqlite3
db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE bookings(id INTEGER PRIMARY KEY, customer INT, booked INT)")
db.executemany("INSERT INTO bookings VALUES(?,?,?)",
               [(1,7,10), (2,7,11), (3,7,11), (4,8,12)])
q = "SELECT id FROM bookings WHERE customer=7 ORDER BY booked DESC,id DESC LIMIT 2"
before = db.execute(q).fetchall()
db.execute("CREATE INDEX history ON bookings(customer, booked DESC, id DESC)")
after = db.execute(q).fetchall()
print(before, after)
assert before == after == [(3,), (2,)]
```

Expected output

```text
[(3,), (2,)] [(3,), (2,)]
```

Customer eight has the newest booking overall and must be excluded. Booking three wins the time tie. This four-row test checks correctness only. To inspect the local plan, run the same query prefixed with EXPLAIN QUERY PLAN and compare the access paths before and after index creation.

**[C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md)** — Run the larger PostgreSQL comparison. Locate the scan type, rows examined and any sort. Check whether the ordered result stayed identical before interpreting the timing.

## Design tradeoffs and production signals

Index important predicates and ordering based on real workload. Indexing a low-cardinality status like “active” may not pay off if most rows qualify; an engine-specific partial index can help when only a small subset is queried. Observe execution plans, rows read versus returned, cache behavior, and index maintenance cost. Test index builds under production-like traffic.

## Practice

Will an index on `(event_id, booked_at)` necessarily make a query that only filters by `booked_at` fast?

<details>
<summary>Worked answer</summary>

No. Time order is grouped within each event, so a query across all events may still examine much of the index. Compare plans; if the query is frequent, a time-leading index or another access strategy may fit better.

</details>

## Interview scenarios

1. Would this index also return the newest bookings across all customers in one ordered walk?
2. Why might a scan still win for a small table?

<details>
<summary>Worked answers</summary>

1. Customer groups come first. Time order restarts inside each group. A global feed needs a different ordering or a merge.
2. Reading a few pages sequentially may cost less than navigating an index and fetching rows. Compare representative plans and data sizes before forcing a choice.

</details>

## Key takeaways

Match the index to the filter and order. Verify deterministic results and measure write overhead alongside read savings.

## References

[Primary reading](https://www.postgresql.org/docs/current/indexes.html)
