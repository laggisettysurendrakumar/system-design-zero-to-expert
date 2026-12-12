# Message Ordering

[Previous lesson](14-dead-letter-queues.md) · [Module index](README.md) · [Next lesson](16-event-replay.md)

**Before you start.** Understand per-booking sequence numbers.

**Learning objective.** Keep state correct when different workers finish in a different order.

## What it means

**Message ordering** is a guarantee about which messages a consumer will see or process first. Its scope can be a single partition, session or business key. Delivery order, processing completion order and business effect order are distinct.

## Why it matters

BookingConfirmed should not overwrite a newer BookingCanceled state when a retry arrives late. Ordering must be tied to the object that needs it, rather than requiring an expensive global order for unrelated work.

## Everyday analogy

A clerk keeps one folder per booking and writes changes on numbered pages. There is no need to sort all folders together. If two clerks handle the same folder concurrently, receiving pages in order does not guarantee filing finishes in order.

## Follow a booking request

1. Key related events by booking ID and include a source version.
2. Route that key to the same ordering unit if the broker supports it.
3. Apply state transitions using version checks and clear gap rules. A cache projection can ignore an older version; other workflows may need to wait for missing prerequisites.
4. Re-assess after changing partition count, adding concurrent processing, or redriving old events.

## Worked example

A worker gets Confirmed v2 and Canceled v3 in order, but v2 has a slow dependency and completes last. A conditional update that refuses to replace v3 with v2 protects the view. If all intermediate side effects matter, skipping versions is not enough; serialize or recover the missing sequence.

## Decision walkthrough — Receive booking change

A cinema emits hold version 1, confirmation 2 and cancellation 3. Worker 3 finishes before worker 2. If each message is a complete authoritative snapshot, replacing only with a higher version prevents reopening a cancelled seat. If each is a delta, version 3 may require the payment reference from 2. Buffer it and recover the gap. Limit the waiting buffer and pause only the affected booking when possible.

```mermaid
flowchart TD
  A["Receive booking change"] --> B{"Next version?"}
  B -->|Yes| C["Apply change"]
  B -->|No| D["Check current and missing versions"]
  D --> E{"Gap filled and new change eligible?"}
  E -->|Yes| C
  E -->|No| F["Ignore duplicate or hold for repair"]
```

**A second domain.** A warehouse receives stock changes of plus ten and minus seven. The final arithmetic may commute, but processing the withdrawal first could trigger an incorrect shortage alert. Enforce order where intermediate actions matter.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
latest = 0
status = "none"
for v,s in [(1,"held"),(3,"cancelled"),(2,"paid")]:
    if v>latest:
        latest,status = v,s
print(latest,status)
```

Expected output

```text
3 cancelled
```

This example uses full snapshots. A sequence of dependent changes cannot safely skip version 2. In Lab 11 distinguish broker record order from completion order in application workers.

## Design tradeoffs and production signals

Require ordering only where business invariants need it. A single global partition reduces parallelism; per-key order can still concentrate hot work. Track out-of-order and missing-version counts, skew, blocked work, and completion timing separately from broker delivery.

## Practice

The broker promises FIFO delivery to one queue. Can you safely assume two concurrent workers finish in that order?

<details>
<summary>Worked answer</summary>

No. One job can take longer or retry. Use serial processing per relevant key or explicit version/ordering rules around effects.

</details>

## Interview scenario

Do you need one partition for all bookings to preserve order?

<details>
<summary>Worked answer</summary>

Usually the requirement is per booking. Use a stable booking key and coordinate completion within that key. Independent bookings can proceed concurrently.

</details>

## What to remember

Identify the entity whose order matters and whether each message replaces state or modifies it.

## Further reading and practice

[C# lab — kafka producer consumer](../hands-on-labs/csharp/11-kafka-producer-consumer/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-sessions)
