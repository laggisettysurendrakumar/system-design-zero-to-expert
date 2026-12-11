# Message Ordering

[Previous lesson](14-dead-letter-queues.md) · [Module index](README.md) · [Next lesson](16-event-replay.md)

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

## Design tradeoffs and production signals

Require ordering only where business invariants need it. A single global partition reduces parallelism; per-key order can still concentrate hot work. Track out-of-order and missing-version counts, skew, blocked work, and completion timing separately from broker delivery.

## Practice

The broker promises FIFO delivery to one queue. Can you safely assume two concurrent workers finish in that order?

<details>
<summary>Worked answer</summary>

No. One job can take longer or retry. Use serial processing per relevant key or explicit version/ordering rules around effects.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-sessions)
