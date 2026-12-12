# Azure Event Hubs

[Previous lesson](11-azure-service-bus.md) · [Module index](README.md) · [Next lesson](13-backpressure.md)

**Before you start.** Understand partitions and saved reading positions.

**Learning objective.** Plan independent readers and identify when a checkpoint cannot recover the stream.

## What it means

**Azure Event Hubs** is a managed event-streaming platform. Producers send events to a partitioned log, and consumer groups read retained events with their own progress. A **checkpoint** records where a consumer can resume; it is not proof by itself that an outside effect succeeded.

## Why it matters

High-volume telemetry, activity events or analytics streams often need durable ingestion and independent consumers. A stream is not the same as a command queue where each message gets individually settled or dead-lettered by the broker.

## Everyday analogy

A row of notebooks records visitors' activity. Separate analysts follow their own bookmarks. A bookmark may be advanced too soon, and there is a policy for how long notebooks remain available.

## Follow a booking request

1. Send high-volume booking activity events using a partition key aligned with the ordering requirement, such as event ID for a venue view.
2. Give engagement analytics and an operations dashboard different consumer groups when they need independent progress.
3. Checkpoint after recording required effects. Ensure a crash before checkpoint cannot duplicate those effects in the output.
4. Decide how to handle unprocessable events in application code and how to rebuild from retained data or archived records.

## Worked example

A dashboard is offline longer than the stream retains events. Its checkpoint position may refer to data that is no longer available. Rebuild from an archive or the authoritative system under a documented procedure rather than declaring the dashboard complete from the checkpoint alone.

## Decision walkthrough — Resume dashboard

A cinema dashboard consumes attendance events separately from a forecasting service. Each needs its own progress per partition. At 2,000 events per second an hour offline creates 7.2 million unread events. A reader capable of 3,000 per second catches up at 1,000 per second while new events arrive. Recovery needs another two hours if the required data remains retained. Watch the oldest unread event, especially on the busiest partition.

```mermaid
flowchart TD
  A["Resume dashboard"] --> B{"Required position retained?"}
  B -->|Yes| C["Read partition from checkpoint"]
  B -->|No| D["Locate archived interval"]
  D --> E{"Gap restored and checkpoint aligned?"}
  E -->|Yes| C
  E -->|No| F["Mark dashboard incomplete"]
```

**A second domain.** A factory sends vibration measurements from many machines. Partitioning by machine keeps each device’s observations together. One unusually busy machine can dominate a partition. Compare per-partition rates before expanding the group.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
backlog = 2000*3600
for capacity in [1500,2000,3000]:
    spare = capacity-2000
    print(backlog//spare if spare>0 else "growing" if spare<0 else "flat",end=" ")
```

Expected output

```text
growing flat 7200
```

The last number is seconds. Lab 11 illustrates independent progress using Kafka. This calculation assumes steady rates and models no Azure provisioning or service limits.

## Design tradeoffs and production signals

Choose Event Hubs for event ingestion, retained streams and replay. Prefer a task queue such as Service Bus for individual command settlement or dead-letter handling when those features matter. Observe throughput, lag and skew by partition, finished checkpoints, and data gaps. Verify current throughput and retention for your tier.

## Practice

Two teams share one consumer group and expect both to independently see every event. Is this the right setup?

<details>
<summary>Worked answer</summary>

Not normally. Members of one group share consumption work and progress. Use distinct consumer groups for independent processing and plan retention so both can catch up.

</details>

## Interview scenario

A reader stores progress before committing a dashboard update. What can go wrong?

<details>
<summary>Worked answer</summary>

A crash can skip uncommitted results. Save progress after durable processing and tolerate duplicates, or coordinate the output and checkpoint in one transaction where possible.

</details>

## What to remember

Retention, checkpoint accuracy and spare processing capacity jointly determine recoverability.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/event-hubs/event-hubs-features)
