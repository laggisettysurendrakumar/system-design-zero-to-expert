# Wide-Column Databases

[Previous lesson](05-graph-databases.md) · [Module index](README.md) · [Next lesson](07-data-modeling.md)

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

## Design tradeoffs and production signals

Design from the small set of queries and size the worst expected partitions, not the average. Bucketing reduces the size of a group but increases fan-out when reads span many groups. Observe partition sizes, hot keys, timeouts, and repair or compaction pressure. Choose an engine with transactional semantics that match the operation when one-off lookups are not enough.

## Practice

A product manager now wants to list an arbitrary customer's actions across events. The existing table is partitioned by event and time. What would you build?

<details>
<summary>Worked answer</summary>

If that lookup must be fast and common, build a customer-keyed table or projection with bounded time groups. Avoid a full scan of the event-oriented table for regular requests. Define how delayed or failed projection updates are observed and repaired.

</details>

[Primary reading](https://cassandra.apache.org/doc/latest/cassandra/developing/data-modeling/data-modeling_logical.html)
