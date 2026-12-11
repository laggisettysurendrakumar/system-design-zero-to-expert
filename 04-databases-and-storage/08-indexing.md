# Indexing

[Previous lesson](07-data-modeling.md) · [Module index](README.md) · [Next lesson](09-b-tree-and-lsm-tree.md)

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

## Design tradeoffs and production signals

Index important predicates and ordering based on real workload. Indexing a low-cardinality status like “active” may not pay off if most rows qualify; an engine-specific partial index can help when only a small subset is queried. Observe execution plans, rows read versus returned, cache behavior, and index maintenance cost. Test index builds under production-like traffic.

## Practice

Will an index on `(event_id, booked_at)` necessarily make a query that only filters by `booked_at` fast?

<details>
<summary>Worked answer</summary>

No. Time order is grouped within each event, so a query across all events may still examine much of the index. Compare plans; if the query is frequent, a time-leading index or another access strategy may fit better.

</details>

[Primary reading](https://www.postgresql.org/docs/current/indexes.html)
