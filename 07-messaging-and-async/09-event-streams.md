# Event Streams

[Previous lesson](08-kafka-topics-partitions-brokers-and-groups.md) · [Module index](README.md) · [Next lesson](10-rabbitmq.md)

## What it means

An **event stream** is a sequence of recorded facts produced over time, such as “seat held” or “booking canceled.” Consumers can read and transform those facts. A **projection** is a derived view, such as the current booking totals, built from the events.

## Why it matters

Several teams can interpret the same history independently, and a lost derived view can be rebuilt if the necessary history is retained. Consumers still need rules for late, duplicate and reordered items.

## Everyday analogy

A cinema keeps an activity journal rather than only the latest count on a whiteboard. Different staff can calculate ticket sales and cancellations from it. Rebuilding works only if the relevant journal pages and their meanings are still available.

## Follow a booking request

1. Emit a versioned event after each authoritative booking change. Distinguish a fact that occurred from a command asking for work.
2. A consumer reads events and updates a reporting projection while storing its progress.
3. When processing by event time, specify what happens when a late event arrives after a reporting period closes.
4. For a rebuild, replay into a separate view or mode and validate it before serving traffic. Do not replay irreversible external actions accidentally.

## Worked example

At 10:05, a reporting consumer receives a 10:01 cancellation after it already published the 10:00–10:02 count. It must either revise the earlier time bucket or follow an explicit lateness rule. Treating arrival time as event time produces a different metric and should be named.

## Design tradeoffs and production signals

Use streams for historical processing and independent derived views, not as an automatic requirement for every workflow. Verify retention, ordering scope, schema compatibility and deletion obligations. Observe event lag, projection errors, replay progress and conflicting version updates.

## Practice

A receipt service loses its projection and replays a month of events. Should the replay send every receipt again?

<details>
<summary>Worked answer</summary>

No. Rebuild the internal view without external sends, or rely on proven durable deduplication for those sends. Replay is a processing mode with its own safety requirements.

</details>

[Primary reading](https://kafka.apache.org/documentation/)
