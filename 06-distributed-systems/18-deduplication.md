# Deduplication

[Previous lesson](17-exponential-backoff-and-jitter.md) · [Module index](README.md) · [Next lesson](19-distributed-locks.md)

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

## Design tradeoffs and production signals

Choose identifiers that distinguish legitimate repeated actions. A customer ID alone would merge all of someone's bookings. Track duplicates, rejected key collisions, retention, and late replays. Verify deduplication behavior across concurrency, restarts, and historical replay.

## Practice

If a message can be redelivered 30 days later but deduplication records expire after two days, what should you promise?

<details>
<summary>Worked answer</summary>

Not permanent deduplication. Either retain the identity through the supported replay window, make the durable effect naturally idempotent, or isolate replays so old events cannot repeat current effects.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/service-bus-messaging/duplicate-detection)
