# At-Least-Once Delivery

[Previous lesson](04-at-most-once-delivery.md) · [Module index](README.md) · [Next lesson](06-exactly-once-semantics.md)

## What it means

**At-least-once delivery** means the system aims for one or more deliveries rather than losing a message, under its durability, retention, and recovery assumptions. The same message may arrive several times. A business effect still needs its own protection.

## Why it matters

A worker can finish just before its acknowledgement is lost. Resending avoids silently losing work, but the recipient must recognize repeats rather than treating each delivery as a new action.

## Everyday analogy

A courier keeps returning until someone signs for a parcel. If the signature was lost, the next courier may bring it again. The recipient checks the parcel ID rather than putting two copies into the customer’s order.

## Follow a booking request

1. Publish BookingConfirmed with a stable event ID and verify the broker acceptance guarantees you depend on.
2. Consume the event and store the benefit, such as loyalty points, and its event ID together in a local transaction.
3. Acknowledge after that transaction succeeds. A lost acknowledgement lets the broker deliver it again.
4. On the duplicate, verify the event ID and skip the second effect, then acknowledge. Cover replays and expiry separately.

## Worked example

In a simple run of 1,000 messages, five workers crash after committing but before acknowledgement. There may be 1,005 deliveries, not 1,005 intended business effects. With durable deduplication on the event ID, the ledger still records one effect per genuine event.

## Design tradeoffs and production signals

Check retention and failure limits before promising no loss. Limit repeated poison messages, ensure progress is durable, and inspect acknowledgement timing. Monitor redeliveries and business outcomes separately; a high redelivery rate may indicate crashes or visibility windows that are too short.

## Practice

Can the producer avoid all duplicate effects by setting an at-least-once policy on the broker?

<details>
<summary>Worked answer</summary>

No. The producer and broker handle delivery, not the downstream business transaction. The consumer and external dependencies need an idempotent or reconciled effect.

</details>

[Primary reading](https://kafka.apache.org/documentation/#semantics)
