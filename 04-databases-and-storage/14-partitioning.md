# Partitioning

[Previous lesson](13-sharding.md) · [Module index](README.md) · [Next lesson](15-database-transactions.md)

## What it means

**Partitioning** divides a table or dataset into smaller parts by a rule. Partitions might live within one database or be spread across systems. **Partition pruning** is when the engine can skip parts that cannot match the query. Partitioning and sharding overlap, but not every partitioned table is deployed across separately managed servers.

## Why it matters

Breaking data into relevant parts can reduce the work needed to query or retire a portion. It does not automatically provide more computing capacity or make a query fast when that query needs every partition.

## Everyday analogy

A store files receipts in one drawer per month. Looking up November receipts is easier, and removing last year's records is simpler. If customers ask for every purchase by surname and do not know the date, opening every drawer is still work.

## Follow a booking request

1. Partition historical booking activity by UTC calendar month, choosing half-open ranges such as November 1 inclusive to December 1 exclusive.
2. Write queries with matching time boundaries so the planner can identify the relevant partitions.
3. Add local indexes appropriate for each partition's common queries, and create future partitions before their data arrives.
4. Define retention and legal exceptions before dropping old partitions. Maintain authoritative seat state separately if bookings outlive the activity retention period.

## Worked example

With 24 equal monthly partitions and a query spanning exactly two months, pruning can reduce the partitions visited from 24 to 2. That is not automatically a 12× speedup: index choice, cache state, data skew and result size still matter. Inspect the plan to see what was actually scanned.

## Design tradeoffs and production signals

Range partitioning helps time-based queries and retention; hashing can spread writes but makes range scans less local. Avoid hundreds of tiny partitions without evidence and verify rules around cross-partition uniqueness in your engine. Track partitions scanned, planner time, write skew, and whether upcoming partitions exist. Test boundaries and time-zone assumptions.

## Practice

A user queries bookings from “today” in India, but data is partitioned by UTC day. Is it safe to scan only today's UTC partition?

<details>
<summary>Worked answer</summary>

No. One local day can span two UTC days. Convert the start and exclusive end of the intended local day into UTC and let those bounds select the appropriate partitions.

</details>

[Primary reading](https://www.postgresql.org/docs/current/ddl-partitioning.html)
