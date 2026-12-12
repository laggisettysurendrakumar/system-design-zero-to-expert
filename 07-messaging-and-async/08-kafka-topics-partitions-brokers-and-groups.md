# Kafka Topics, Partitions, Brokers and Consumer Groups

[Previous lesson](07-apache-kafka.md) · [Module index](README.md) · [Next lesson](09-event-streams.md)

**Before you start.** Understand a topic as a named sequence of related events.

**Learning objective.** Separate partition ownership, broker placement and consumer group parallelism.

## What it means

A Kafka **topic** names a stream of records. A **partition** is an ordered shard of that stream, a **broker** is a server hosting partitions or their replicas, and a **consumer group** coordinates readers that share work. An **offset** is a position within a particular partition.

## Why it matters

The partition key affects both ordering and capacity. You can increase parallelism with partitions, but there is no default global order across them, and one busy key can concentrate work on one partition.

## Everyday analogy

A topic is a bookshelf, partitions are numbered journals, brokers are cabinets, and a consumer group is a reading team dividing the journals. A bookmark in journal 3 does not tell you your place in journal 4.

## Follow a booking request

1. Publish booking lifecycle events to a topic using booking ID as the key when per-booking order matters.
2. With a stable routing scheme, changes for the same booking go to the same partition.
3. Consumer group members divide partitions among themselves. In the ordinary group model one member at a time handles a partition for that group, and a different group keeps independent progress.
4. Handle rebalances and uncertain processing with durable offsets or idempotency. Check the ordering tradeoff before changing partition count or processing records concurrently.

## Worked example

There are six partitions and eight active consumers in one normal group. At most six consumers can own a partition concurrently; two may be idle. If one partition carries 80% of traffic, increasing consumers alone may not help. Adjust the partition key or workload only if the required order is preserved.

## Decision walkthrough — Start assigned partition

A cinema topic has six partitions. A group of four consumers might divide ownership as 2, 2, 1 and 1. A second analytics group gets its own assignment across the same partitions. If one receipt consumer disappears, the remaining members must take over its partitions and resume from saved progress. New assignments can repeat unfinished work. Record stable booking event IDs before external effects.

```mermaid
flowchart TD
  A["Start assigned partition"] --> B{"Saved progress valid?"}
  B -->|Yes| C["Consume assigned records"]
  B -->|No| D["Recover group checkpoint"]
  D --> E{"Checkpoint within retention?"}
  E -->|Yes| C
  E -->|No| F["Rebuild missing history"]
```

**A second domain.** A sensor fleet sends readings keyed by device. Six partitions with three copies each create 18 partition replicas, yet a single ordinary consumer group still has only six partition assignments at a time. Replicas address a different need from consumer parallelism.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for consumers in [4,8]:
    loads = [0]*consumers
    for partition in range(6):
        loads[partition%consumers] += 1
    print(loads,end=" ")
```

Expected output

```text
[2, 2, 1, 1] [1, 1, 1, 1, 1, 1, 0, 0]
```

This is an illustrative assignment rather than a prediction of a particular assignor. In Lab 11 distinguish the broker running the log from the application reading it.

## Design tradeoffs and production signals

Capacity decisions must consider partition size, hot keys, replicas and broker failure domains. Track lag per partition rather than a topic average. Measure time to rebalance and recover. Configurations or newer consumer models can vary; verify the selected protocol before relying on assignments.

## Practice

Can a consumer compare offset 100 in partition 1 to offset 90 in partition 2 and conclude which booking happened first?

<details>
<summary>Worked answer</summary>

No. Offsets have meaning within a partition only. Use a properly scoped ordering design or independent event metadata for a cross-partition view.

</details>

## Interview scenario

Why can one consumer fall behind even when each owns one partition?

<details>
<summary>Worked answer</summary>

One popular booking key can dominate its partition. Compare records, bytes and processing time per partition. Reconsider key granularity only after checking which events require shared ordering.

</details>

## What to remember

A partition is a unit of ordering and assignment. A consumer group is an independent view of progress.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Primary reading](https://kafka.apache.org/documentation/)
