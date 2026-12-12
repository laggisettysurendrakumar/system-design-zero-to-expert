# Consumer idempotency

[Previous lesson](19-message-schema-evolution.md) · [Module index](README.md) · [Next module](../08-architecture-patterns/README.md)

**Before you start.** Understand redelivery and unique database keys.

**Learning objective.** Prevent a duplicate event from applying the same business effect twice.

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

## Decision walkthrough — Handle purchase

A cinema awards 25 points for B42. Two workers receive copies of the confirmation. Each can read an empty ledger before either inserts. A check followed by an unrelated update is unsafe. Enforce a unique award key and commit the ledger entry with the balance update. Acknowledge only after commit. If another event ID represents the same purchase, the business key still protects it. A legitimate adjustment needs its own operation identity.

```mermaid
flowchart TD
  A["Handle purchase"] --> B{"Business effect already committed?"}
  B -->|Yes| C["Acknowledge saved outcome"]
  B -->|No| D["Attempt unique ledger insert and credit"]
  D --> E{"Committed or verified duplicate?"}
  E -->|Yes| C
  E -->|No| F["Retry unresolved operation"]
```

**A second domain.** A subscription service extends membership by 30 days per invoice. Replaying one invoice twice must add only 30 days. A new invoice for the next month must add another 30. Keying only by customer would lose the second extension.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
invoices = [("E1","I7"),("E2","I7"),("E3","I8")]
days = {}
for event,invoice in invoices:
    days.setdefault(invoice,30)
print(len(invoices),sum(days.values()))
```

Expected output

```text
3 60
```

Three event IDs represent two invoices. Tracking event ID alone would grant 90 days. Lab 13 demonstrates durable duplicate handling. Compare its key with the business identity required for invoice extension.

## Design tradeoffs and production signals

Do not rely on “we usually don't see duplicates.” Test concurrent redelivery, crash points and the same event replayed after restarts. Monitor duplicate skips, key collisions, processed-record expiry and business mismatches. Treat the scope of each durable effect as the source of truth.

## Practice

The same customer makes two legitimate purchases. Can you deduplicate using their customer ID?

<details>
<summary>Worked answer</summary>

No. That would suppress a valid second purchase. Use the event or booking-operation identity within the consumer's scope, and test that distinct purchases both produce their intended effects.

</details>

## Interview scenario

When can you remove a processed marker?

<details>
<summary>Worked answer</summary>

After the replay horizon only if another durable rule still prevents damaging duplicates or older events cannot return. Check manual replay and archived input before expiring evidence.

</details>

## What to remember

Choose identity from the promised effect and commit the evidence alongside that effect.

## Further reading and practice

[C# lab — idempotent consumer](../hands-on-labs/csharp/13-idempotent-consumer/README.md)

[Primary reading](https://aws.amazon.com/builders-library/making-retries-safe-with-idempotent-APIs/)
