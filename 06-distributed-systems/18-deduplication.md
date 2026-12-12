# Deduplication

[Previous lesson](17-exponential-backoff-and-jitter.md) · [Module index](README.md) · [Next lesson](19-distributed-locks.md)

**Before you start.** Distinguish a business event from a delivery attempt.

**Learning objective.** Choose a deduplication identity and retention period.

## What it means

**Deduplication** detects multiple copies or deliveries of the same logical item, typically using a stable identifier. It complements idempotency: deduplication detects repeats, while idempotent handling prevents repeats from adding effects even if they reach business logic.

## Why it matters

Messages can be redelivered after a worker commits but fails before acknowledging. A booking system must avoid awarding loyalty points or updating stock twice for the same reservation event.

## Everyday analogy

A clerk stamps a receipt number after awarding points. Another copy of that receipt does not earn more points. If the stamp and the award are separate and the clerk can disappear between them, a copy can still slip through.

## Follow a booking request

1. Emit a stable event ID per genuine booking outcome. Retransmissions keep that ID.
2. Within the consumer, claim the event by a unique key scoped to that consumer and apply the effect atomically when they share a database.
3. Acknowledge delivery only after the durable unit succeeds. If the result is already present, acknowledge the duplicate without applying the effect again.
4. If the effect is external, use its idempotency support or a durable workflow and reconciliation. Set retention to cover replays you support.

## Worked example

A worker writes a “processed” marker, then crashes before granting points. On redelivery it skips the event, so the points are missing. If it grants points first and crashes before marking, they may be doubled. Commit both together in one database transaction when possible.

## Decision walkthrough — Receive event

The cinema publishes E7 for a confirmed booking. Both the email worker and loyalty worker must handle E7 once. A shared marker keyed only by E7 lets one worker suppress the other. Include consumer identity and keep the original event ID on redelivery. Save the marker with the local effect. If a crash happens after commit but before acknowledgment, the next delivery can safely acknowledge the existing result.

```mermaid
flowchart TD
  A["Receive event"] --> B{"Consumer already applied this ID?"}
  B -->|Yes| C["Acknowledge delivery"]
  B -->|No| D["Commit effect and marker"]
  D --> E{"Commit verified?"}
  E -->|Yes| C
  E -->|No| F["Leave unacknowledged"]
```

**A second domain.** A rewards program receives 80 purchases per second. Keeping one marker per purchase for seven days needs 48,384,000 records. A replay from an older archive can exceed that window. Rebuild reports separately from live reward issuance.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
seen = set()
for worker in ["email","points","email","points"]:
    seen.add((worker,"E7"))
print(sorted(seen))
```

Expected output

```text
[('email', 'E7'), ('points', 'E7')]
```

Four deliveries represent two intended effects. A set models identity only. Lab 13 demonstrates where to put the durable check so simultaneous handlers cannot both apply a change.

## Design tradeoffs and production signals

Choose identifiers that distinguish legitimate repeated actions. A customer ID alone would merge all of someone's bookings. Track duplicates, rejected key collisions, retention, and late replays. Verify deduplication behavior across concurrency, restarts, and historical replay.

## Practice

If a message can be redelivered 30 days later but deduplication records expire after two days, what should you promise?

<details>
<summary>Worked answer</summary>

Not permanent deduplication. Either retain the identity through the supported replay window, make the durable effect naturally idempotent, or isolate replays so old events cannot repeat current effects.

</details>

## Interview scenario

Why not hash the payload and suppress matching hashes?

<details>
<summary>Worked answer</summary>

Two legitimate purchases can have identical amounts and products. A replay may also differ in delivery metadata. Use a stable producer-assigned event ID and verify unexpected content changes separately.

</details>

## What to remember

Deduplicate per intended effect and retain evidence through the relevant replay window.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/duplicate-detection)
