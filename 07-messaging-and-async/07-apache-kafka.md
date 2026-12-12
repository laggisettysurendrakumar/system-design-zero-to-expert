# Apache Kafka

[Previous lesson](06-exactly-once-semantics.md) · [Module index](README.md) · [Next lesson](08-kafka-topics-partitions-brokers-and-groups.md)

**Before you start.** Know what an append-only record is.

**Learning objective.** Trace a retained booking event through consumption and replay.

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

## Decision walkthrough — Restart report

The cinema appends three booking events at offsets 40, 41 and 42 in one partition. A projection processes 40 and 41 and commits 42 as the next offset to read. After a crash it resumes at 42. If the projection had written 41 but committed only 41 as the next offset, that event would repeat. Make the projection update safe to replay or coordinate progress with its output.

```mermaid
flowchart TD
  A["Restart report"] --> B{"Saved offset still available?"}
  B -->|Yes| C["Read from saved position"]
  B -->|No| D["Restore compatible snapshot"]
  D --> E{"Resume point retained?"}
  E -->|Yes| C
  E -->|No| F["Report history gap"]
```

**A second domain.** A transit operator retains station arrivals for seven days. A new delay report can start from retained data without asking vehicles to resend it. If a ten-day report is required, supplement the missing three days from an archive.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
records = list(range(40,43))
for next_offset in [41,42,43]:
    print([x for x in records if x>=next_offset],end=" ")
```

Expected output

```text
[41, 42] [42] []
```

These offsets are consecutive for illustration. Production logs can have gaps. Lab 11 lets you associate records with a topic and partition. Never compare offsets across partitions as a global time order.

## Design tradeoffs and production signals

Choose Kafka when retention, independent consumption and ordered partitions fit. A short-lived task queue may be simpler when independent replay is not required. Monitor replication health, producer errors, partition skew, consumer lag and disk headroom. Plan schema changes and replay effects early.

## Practice

A consumer reads every event in a topic today. Does that remove it so another consumer group cannot read it tomorrow?

<details>
<summary>Worked answer</summary>

No. Independent groups can read retained records from their own offsets. Records might disappear according to topic retention or compaction rules, not merely because one group read them.

</details>

## Interview scenario

What happens when the consumer is offline longer than retention?

<details>
<summary>Worked answer</summary>

The required position may no longer exist. Restore a compatible snapshot or archive and reconcile missing effects before resuming. Automatically skipping to the latest position can hide loss.

</details>

## What to remember

Retention enables independent replay only while the required history remains available.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Primary reading](https://kafka.apache.org/documentation/)
