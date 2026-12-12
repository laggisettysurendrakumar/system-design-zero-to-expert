# At-Most-Once Delivery

[Previous lesson](03-publish-subscribe.md) · [Module index](README.md) · [Next lesson](05-at-least-once-delivery.md)

**Before you start.** Know what acknowledgment means.

**Learning objective.** Identify a tolerable loss window and provide a repair path.

## What it means

**At-most-once delivery** means a given message is delivered zero or one time within the stated boundary. Missing an item is possible. This is not the same as saying the original publisher never created two different messages for the same activity.

## Why it matters

Dropping occasional data may be cheaper than tracking durable delivery when the data is replaceable. It is unsafe for work such as refunding a customer if the application has no other recovery path.

## Everyday analogy

A station announcement is spoken once. People in the room hear it; anyone arriving later may miss it. Repeating an important safety notice would be a different policy.

## Follow a booking request

1. Broadcast a transient update suggesting that a seat map refresh, when periodic refresh can recover missed hints.
2. Configure the channel or consumer so it will not retry delivery within the specified scope, or acknowledge before processing only when loss is accepted.
3. If the worker crashes after that acknowledgement, the hint can be lost.
4. Keep purchase confirmations and payments on a separate durable path with a verifiable result.

## Worked example

An analytics pipeline receives 10,000 optional presence hints and loses 0.2%, or about 20 under that estimate. This may be acceptable for rough audience estimates but not if the hints authorize entry. State the accepted loss and check that real loss stays within that target.

## Decision walkthrough — Receive refresh hint

The cinema sends a hint to refresh a public seat map. If the consumer takes responsibility before drawing the map and crashes, that delivery will not be retried under an at-most-once policy. With a full refresh every 15 seconds, the next successful poll can repair the display. Always check the seat again when claiming it. Losing the only payment instruction would be unacceptable because a map refresh cannot reconstruct a charge.

```mermaid
flowchart TD
  A["Receive refresh hint"] --> B{"Rendered successfully?"}
  B -->|Yes| C["Show latest map"]
  B -->|No| D["Wait for scheduled refresh"]
  D --> E{"Snapshot retrieved?"}
  E -->|Yes| C
  E -->|No| F["Mark view outdated"]
```

**A second domain.** A weather display accepts a new temperature every ten seconds. Dropping one update can be reasonable if the next reading replaces it. Missing one increment in a rainfall total would permanently undercount unless a cumulative reading follows.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
taken = [1,2,3,4]
rendered = [x for x in taken if x!=3]
print(rendered,sorted(set(taken)-set(rendered)))
```

Expected output

```text
[1, 2, 4] [3]
```

Message 3 was taken and lost. Message 4 repairs the state only if it includes a complete replacement or triggers a reload. Compare with Lab 12’s acknowledgment after processing.

## Design tradeoffs and production signals

Use where repeated updates or another authority heal loss, and where the service-level goal permits it. Avoid mixing replaceable telemetry with financial or irreversible work. Observe source versus received counts, processing loss, and data bias; dropped messages may not be uniformly distributed.

## Practice

A worker acknowledged once, then crashed before recording a refund. Is at-most-once a success for this business workflow?

<details>
<summary>Worked answer</summary>

No. The queue followed a delivery policy but the customer did not get the required outcome. Use durable execution with reconciliation and safe retries instead.

</details>

## Interview scenario

A system reports zero duplicates. Does that establish reliability?

<details>
<summary>Worked answer</summary>

No. Measure accepted IDs against completed effects and count missing operations. A system dropping every message would also report zero duplicates.

</details>

## What to remember

Accept loss only when the missing work can be tolerated or reconstructed.

## Further reading and practice

[C# lab — rabbitmq processing](../hands-on-labs/csharp/12-rabbitmq-processing/README.md)

[Primary reading](https://kafka.apache.org/documentation/#semantics)
