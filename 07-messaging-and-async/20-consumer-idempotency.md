# Consumer idempotency

[Previous lesson](19-message-schema-evolution.md) · [Module index](README.md) · [Next module](../08-architecture-patterns/README.md)

## What it means

**Consumer idempotency** means processing the same logical event again does not add an extra business effect. A durable processed-event record or a conditional business-state update often supplies the check.

## Why it matters

Workers may crash after updating their store, acknowledge late, or re-read old messages. A correct consumer must keep the actual business result stable through that repetition.

## Everyday analogy

A loyalty clerk can check whether receipt X already earned points before adding them. To survive interruption, the points and the mark “X used” must be recorded together or checked through another authoritative mechanism.

## Follow a booking request

1. Read the event ID and derive the consumer's business operation identity.
2. In a local transaction, enforce a unique processed-event key and update the points balance if this is the first successful processing.
3. Acknowledge the broker only after commit. Another worker attempting the same ID gets the existing result or is safely ignored.
4. If sending an email or payment outside the database, use the provider's proven idempotency or store workflow state and reconcile the result. Spell out replay retention.

## Worked example

Worker A adds 100 points and commits, then loses its acknowledgement. Worker B gets the same event. If it shares the durable unique marker, the ledger still gets 100 points total. If the marker lived only in worker A's memory, worker B might add another 100.

## Design tradeoffs and production signals

Do not rely on “we usually don't see duplicates.” Test concurrent redelivery, crash points and the same event replayed after restarts. Monitor duplicate skips, key collisions, processed-record expiry and business mismatches. Treat the scope of each durable effect as the source of truth.

## Practice

The same customer makes two legitimate purchases. Can you deduplicate using their customer ID?

<details>
<summary>Worked answer</summary>

No. That would suppress a valid second purchase. Use the event or booking-operation identity within the consumer's scope, and test that distinct purchases both produce their intended effects.

</details>

[Primary reading](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/)
