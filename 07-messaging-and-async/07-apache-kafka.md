# Apache Kafka

[Previous lesson](06-exactly-once-semantics.md) · [Module index](README.md) · [Next lesson](08-kafka-topics-partitions-brokers-and-groups.md)

## What it means

**Apache Kafka** is a system that stores streams of records in durable, ordered partitions. Producers append to partitions, and consumers keep track of what they have read. Reading does not immediately remove a record; retention is managed separately.

## Why it matters

A booking event can feed several independent processing teams. They can read at their own pace and, within retention, recover or rebuild outputs without requiring the producer to resend booking history.

## Everyday analogy

Think of append-only journals on different shelves. An analytics team and a receipt team each place their own bookmarks. Old journals may be archived or discarded according to policy, so a bookmark is not a promise of unlimited history.

## Follow a booking request

1. Publish confirmed booking records with a sensible key and stable event ID.
2. Configure replication and producer acknowledgement to meet the loss tolerance. Treat a successful publish separately from consumer processing.
3. Each consumer application tracks progress with offsets. A read group can replay retained data under a deliberately chosen strategy.
4. Keep payment and booking state in their authoritative systems. Kafka histories can aid rebuilding but not substitute for write invariants.

## Worked example

A pipeline receives 2,000 records/s of roughly 1 KB each. That is about 2 MB/s or 172.8 GB per day in decimal units before compression, protocol overhead and replicas. With three fully retained copies, a rough uncompressed payload budget is up to about 518 GB/day across brokers. Size with observed bytes and retention.

## Design tradeoffs and production signals

Choose Kafka when retention, independent consumption and ordered partitions fit. A short-lived task queue may be simpler when independent replay is not required. Monitor replication health, producer errors, partition skew, consumer lag and disk headroom. Plan schema changes and replay effects early.

## Practice

A consumer reads every event in a topic today. Does that remove it so another consumer group cannot read it tomorrow?

<details>
<summary>Worked answer</summary>

No. Independent groups can read retained records from their own offsets. Records might disappear according to topic retention or compaction rules, not merely because one group read them.

</details>

[Primary reading](https://kafka.apache.org/documentation/)
