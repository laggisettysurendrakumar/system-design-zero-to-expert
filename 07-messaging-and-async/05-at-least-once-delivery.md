# At-Least-Once Delivery

[Previous lesson](04-at-most-once-delivery.md) · [Module index](README.md) · [Next lesson](06-exactly-once-semantics.md)

**Before you start.** Understand durable processing and broker acknowledgment.

**Learning objective.** Identify the crash window that creates a duplicate delivery.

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

## Decision walkthrough — Receive loyalty event

The cinema credits 50 loyalty points and commits the ledger entry. The worker disconnects before acknowledging the message. Another delivery is expected. Store the event ID under a unique constraint in the same transaction as the credit. If the marker already exists, verify the original outcome and acknowledge. Writing the marker before an unrelated credit could instead suppress a missing effect.

```mermaid
flowchart TD
  A["Receive loyalty event"] --> B{"Credit already recorded?"}
  B -->|Yes| C["Acknowledge"]
  B -->|No| D["Commit marker and credit"]
  D --> E{"Commit confirmed?"}
  E -->|Yes| C
  E -->|No| F["Reconcile on redelivery"]
```

**A second domain.** An online shop processes 1,000 invoices and sees 25 redeliveries. Counting 1,025 deliveries as completed invoices inflates the total by 2.5%. Compare distinct invoice effects with deliveries and investigate missing IDs too.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
events = ["E1","E1","E2"]
ledger = {}
for e in events:
    ledger.setdefault(e,50)
print(50*len(events),sum(ledger.values()))
```

Expected output

```text
150 100
```

The naive balance includes a duplicate. The dictionary represents unique ledger entries. Lab 13 shows how a durable store can make that property survive a restart.

## Design tradeoffs and production signals

Check retention and failure limits before promising no loss. Limit repeated poison messages, ensure progress is durable, and inspect acknowledgement timing. Monitor redeliveries and business outcomes separately; a high redelivery rate may indicate crashes or visibility windows that are too short.

## Practice

Can the producer avoid all duplicate effects by setting an at-least-once policy on the broker?

<details>
<summary>Worked answer</summary>

No. The producer and broker handle delivery, not the downstream business transaction. The consumer and external dependencies need an idempotent or reconciled effect.

</details>

## Interview scenario

What if the credit goes to a separate provider?

<details>
<summary>Worked answer</summary>

Use a stable provider operation key and reconcile uncertain responses. A local processed flag cannot establish whether a remote action completed after a timeout.

</details>

## What to remember

Design for redelivery between durable completion and acknowledgment.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://kafka.apache.org/documentation/#semantics)
