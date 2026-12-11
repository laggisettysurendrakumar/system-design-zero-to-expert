# Azure Event Hubs

[Previous lesson](11-azure-service-bus.md) · [Module index](README.md) · [Next lesson](13-backpressure.md)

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

## Design tradeoffs and production signals

Choose Event Hubs for event ingestion, retained streams and replay. Prefer a task queue such as Service Bus for individual command settlement or dead-letter handling when those features matter. Observe throughput, lag and skew by partition, finished checkpoints, and data gaps. Verify current throughput and retention for your tier.

## Practice

Two teams share one consumer group and expect both to independently see every event. Is this the right setup?

<details>
<summary>Worked answer</summary>

Not normally. Members of one group share consumption work and progress. Use distinct consumer groups for independent processing and plan retention so both can catch up.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/event-hubs/event-hubs-features)
