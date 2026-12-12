# Wide-Column Databases

[Previous lesson](05-graph-databases.md) · [Module index](README.md) · [Next lesson](07-data-modeling.md)

**Before you start.** Read a timestamp and sort pairs of values.

**Learning objective.** Estimate partition size and reconstruct a time range across buckets.

## What it means

A **wide-column database** groups related rows by a partition key and commonly orders them within that group by another key. In Cassandra, the **partition key** identifies the group, and **clustering columns** determine row order and help identify rows within it. This is not the same as an analytical columnar database that stores table columns together to run reporting scans.

## Why it matters

A large amount of predictable query traffic can be served efficiently when the data is already grouped the way queries need it. The cost is that you often design separate tables for different queries instead of expecting the database to join or filter broadly at read time.

## Everyday analogy

Imagine filing ticket counter reports in a cabinet by venue and day, then sorting the pages by timestamp. Reading one venue's latest reports is easy. Finding all refunds for a customer across every cabinet is hard without a separate filing arrangement.

## Follow a booking request

1. For booking history by event and time, use a bounded partition such as `(event_id, day)` and cluster by timestamp plus a unique attempt ID.
2. Ask for a small recent range within a known partition, and consult neighboring days only as needed.
3. If customers also need their own recent history, consider a separate table grouped by customer. Decide how a failed update to that copy is retried or repaired.
4. Do not use this activity history alone to decide whether a seat can be sold. Its duplicated views may temporarily disagree.

## Worked example

At 1,000 activity rows per second for one big event, a daily partition could receive 86.4 million rows if that rate continued all day. Hourly buckets would still see 3.6 million at that rate. Use measured row sizes and traffic, consider multiple write buckets for hot events, and account for the extra reads needed to merge buckets.

## What does a smaller partition cost?

Suppose each cinema activity row uses 250 bytes. At 3.6 million rows per hour the raw payload is 900 MB. Ten evenly distributed buckets within each hour average 90 MB each and 100 writes per second each. This ignores replication and storage overhead. An hour boundary limits accumulated size but does nothing to spread simultaneous writes during that hour.

Choose a stable bucket from the attempt ID so retries land in the same place. To read 10:58 through 11:02, query both hours across ten buckets, then merge twenty ordered streams by time and ID. Equal timestamps need that second field. Without it two attempts can collide or appear in a different order on the next page.

If one bucket times out, returning nineteen streams as a complete audit history hides missing records. Retry the missing slice within a deadline or return an explicitly incomplete report. A booking decision should use current seat state independently of this history.

**Fleet telemetry.** A vehicle sending one reading per minute produces 1,440 readings a day. A vehicle and day partition may be enough. Splitting every vehicle into ten buckets would multiply reads without a comparable benefit for this workload.

```mermaid
flowchart TD
A[Event history request] --> B[Enumerate hours and buckets]
B --> C[Read ordered slices]
C --> D{All slices available?}
D -->|No| E[Retry missing slices]
E --> F{Deadline reached?}
F -->|Yes| G[Report incomplete history]
F -->|No| C
D -->|Yes| H[Merge by time and ID]
```

## Experiment — Merge across an hour boundary

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
from collections import defaultdict
from heapq import merge
parts = defaultdict(list)
for minute, attempt in [(58,1), (59,2), (60,3), (60,4), (62,5)]:
    parts[minute // 60, attempt % 2].append((minute, attempt))
print(len(parts))
print(list(merge(*parts.values())))
```

Expected output

```text
4
[(58, 1), (59, 2), (60, 3), (60, 4), (62, 5)]
```

Minutes are relative to 10:00. Each input list is already ordered, which the merge requires. The two records at minute 60 survive because their IDs differ. Production stores should return each slice in clustering order even when events arrive late.

**[C# lab](../hands-on-labs/csharp/08-postgres-indexing/README.md)** — Compare a single ordered customer history with this merge. Identify which ordering the database provides and which comparisons the application must perform across separate partitions.

## Design tradeoffs and production signals

Design from the small set of queries and size the worst expected partitions, not the average. Bucketing reduces the size of a group but increases fan-out when reads span many groups. Observe partition sizes, hot keys, timeouts, and repair or compaction pressure. Choose an engine with transactional semantics that match the operation when one-off lookups are not enough.

## Practice

A product manager now wants to list an arbitrary customer's actions across events. The existing table is partitioned by event and time. What would you build?

<details>
<summary>Worked answer</summary>

If that lookup must be fast and common, build a customer-keyed table or projection with bounded time groups. Avoid a full scan of the event-oriented table for regular requests. Define how delayed or failed projection updates are observed and repaired.

</details>

## Interview scenarios

1. What if one bucket gets half the hourly traffic?
2. Can doubling the number of buckets break old lookups?

<details>
<summary>Worked answers</summary>

1. That bucket receives 1.8 million rows or about 450 MB. Inspect the actual key distribution and the busiest partition before trusting the average.
2. Yes. A reader using only the new mapping may miss historical records. Keep a versioned layout by time period and read the correct layout during migration.

</details>

## Key takeaways

Time buckets bound growth. Additional write buckets spread traffic at the cost of more reads and explicit merging.

## References

[Primary reading](https://cassandra.apache.org/doc/latest/cassandra/developing/data-modeling/data-modeling_logical.html)
