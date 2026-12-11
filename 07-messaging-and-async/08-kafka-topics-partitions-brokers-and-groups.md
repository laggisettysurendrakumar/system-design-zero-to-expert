# Kafka Topics, Partitions, Brokers and Consumer Groups

[Previous lesson](07-apache-kafka.md) · [Module index](README.md) · [Next lesson](09-event-streams.md)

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

## Design tradeoffs and production signals

Capacity decisions must consider partition size, hot keys, replicas and broker failure domains. Track lag per partition rather than a topic average. Measure time to rebalance and recover. Configurations or newer consumer models can vary; verify the selected protocol before relying on assignments.

## Practice

Can a consumer compare offset 100 in partition 1 to offset 90 in partition 2 and conclude which booking happened first?

<details>
<summary>Worked answer</summary>

No. Offsets have meaning within a partition only. Use a properly scoped ordering design or independent event metadata for a cross-partition view.

</details>

[Primary reading](https://kafka.apache.org/documentation/)
