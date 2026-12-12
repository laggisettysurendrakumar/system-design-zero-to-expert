# Event Streams

[Previous lesson](08-kafka-topics-partitions-brokers-and-groups.md) · [Module index](README.md) · [Next lesson](10-rabbitmq.md)

**Before you start.** Tell a fact that happened from a command requesting action.

**Learning objective.** Rebuild a current view from ordered facts while detecting missing history.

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

## Decision walkthrough — Apply next event

The cinema emits HoldCreated, PaymentAuthorized and TicketIssued. A reporting view can reconstruct the status without calling the payment service. Add a booking-specific sequence number. If version 3 arrives before version 2, hold it aside and fetch the gap. Replaying TicketIssued should update the view without sending another ticket. Keep irreversible handlers separate from historical rebuilding.

```mermaid
flowchart TD
  A["Apply next event"] --> B{"Expected sequence?"}
  B -->|Yes| C["Advance projection"]
  B -->|No| D["Inspect missing history"]
  D --> E{"Gap repaired?"}
  E -->|Yes| C
  E -->|No| F["Pause affected booking"]
```

**A second domain.** A parcel stream records collection, transit and delivery. A daily report counts deliveries while a live page shows the last scan. Both use the same facts but keep different checkpoints. If 10,000 events arrive per minute and a reader processes 12,000, a backlog of 60,000 takes 30 minutes to clear.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
events = [(1,"held"),(3,"issued"),(2,"paid")]
pending = {}
version = 0
for n,state in events:
    pending[n] = state
    while version+1 in pending:
        version += 1
        print(pending.pop(version),end=" ")
```

Expected output

```text
held paid issued
```

The buffer releases two records when version 2 arrives. Bound pending storage and define a recovery deadline if the gap never closes. Lab 18 illustrates reconstruction from recorded events.

## Design tradeoffs and production signals

Use streams for historical processing and independent derived views, not as an automatic requirement for every workflow. Verify retention, ordering scope, schema compatibility and deletion obligations. Observe event lag, projection errors, replay progress and conflicting version updates.

## Practice

A receipt service loses its projection and replays a month of events. Should the replay send every receipt again?

<details>
<summary>Worked answer</summary>

No. Rebuild the internal view without external sends, or rely on proven durable deduplication for those sends. Replay is a processing mode with its own safety requirements.

</details>

## Interview scenario

Is any retained event stream an event-sourced database?

<details>
<summary>Worked answer</summary>

No. A stream can be a partial notification feed derived from a separate authoritative database. Event sourcing requires enough authoritative history to reconstruct the intended state.

</details>

## What to remember

Document event meaning, sequence scope and whether the history is sufficient for recovery.

## Further reading and practice

[C# lab — event sourcing](../hands-on-labs/csharp/18-event-sourcing/README.md)

[Primary reading](https://kafka.apache.org/documentation/)
