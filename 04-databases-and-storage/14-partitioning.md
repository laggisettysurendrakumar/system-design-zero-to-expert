# Partitioning

[Previous lesson](13-sharding.md) · [Module index](README.md) · [Next lesson](15-database-transactions.md)

**Before you start.** Read timestamps and compare inclusive and exclusive bounds.

**Learning objective.** Predict which partitions a query can skip and test midnight boundaries.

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

## Which month owns the final screening?

A customer buys a ticket at 23:59 UTC on November 30 for a December screening. If the cinema partitions by purchase time, the booking belongs to November. A December sales report should exclude it. A December attendance report should include it. Choosing the timestamp means choosing which question will be cheaper to answer.

Suppose each of 24 months contains two million rows. Filtering by two complete purchase months leaves four million candidate rows out of 48 million. Finding one customer inside those four million can still require a local index. A search by booking ID alone gives no time boundary, so consider an ID lookup table if support makes that query frequently.

Before midnight, verify that the next range exists. If a missing partition causes inserts to fail, create the missing range, verify where any fallback rows landed and replay failed requests using their original IDs. Check counts on both sides of midnight before declaring recovery.

**Electricity meters.** A meter can upload yesterday’s readings today. Partitioning by measurement time simplifies usage reports but requires older partitions to accept late data. Partitioning by arrival time helps ingestion audits. Preserve both timestamps even when only one determines placement.

```mermaid
flowchart TD
A[Choose report timestamp] --> B{Filter matches partition key?}
B -->|No| C[Consider all partitions]
B -->|Yes| D[Compare query and partition bounds]
D --> E{Ranges overlap?}
E -->|No| F[Skip partition]
E -->|Yes| G[Search remaining rows]
C --> G
```

## Experiment — Test the instant between months

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
parts = {"Nov": (0, 30), "Dec": (30, 61), "Jan": (61, 92)}
for start, stop in [(29, 30), (30, 31), (29, 31), (30, 61)]:
    names = [name for name, (lo, hi) in parts.items()
             if lo < stop and start < hi]
    print(start, stop, names)
```

Expected output

```text
29 30 ['Nov']
30 31 ['Dec']
29 31 ['Nov', 'Dec']
30 61 ['Dec']
```

Day zero is November 1. Day 30 is December 1. Both ranges exclude their upper endpoint, so touching a boundary does not create overlap. The model assumes nonempty queries. An application should reject reversed bounds and return no rows for an empty range.

**[C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md)** — Inspect the plan for the customer lookup. If you added a purchase date range, what evidence would show which partitions were skipped and which indexes were used inside them?

## Design tradeoffs and production signals

Range partitioning helps time-based queries and retention; hashing can spread writes but makes range scans less local. Avoid hundreds of tiny partitions without evidence and verify rules around cross-partition uniqueness in your engine. Track partitions scanned, planner time, write skew, and whether upcoming partitions exist. Test boundaries and time-zone assumptions.

## Practice

A user queries bookings from “today” in India, but data is partitioned by UTC day. Is it safe to scan only today's UTC partition?

<details>
<summary>Worked answer</summary>

No. One local day can span two UTC days. Convert the start and exclusive end of the intended local day into UTC and let those bounds select the appropriate partitions.

</details>

## Interview scenarios

1. A buyer asks for all orders from December 1 in Hyderabad. Does the December UTC partition suffice?
2. Can the team remove November as soon as December starts?

<details>
<summary>Worked answers</summary>

1. Local midnight starts at 18:30 UTC on November 30. The local day spans two UTC months. Convert both bounds before choosing partitions.
2. Check retention, late arrivals, refunds and recovery requirements. Archive and verify the old records before removing any copy still needed for support.

</details>

## Key takeaways

Choose the timestamp from the query. Test the boundary and inspect the work left after pruning.

## References

[Primary reading](https://www.postgresql.org/docs/current/ddl-partitioning.html)
