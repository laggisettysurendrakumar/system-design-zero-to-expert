# Saga Pattern

[Previous lesson](12-two-phase-commit.md) · [Module index](README.md) · [Next lesson](14-choreography-vs-orchestration.md)

**Before you start.** Know that a committed action may require a separate reversal.

**Learning objective.** Design a saga that can resume after a compensation failure.

## What it means

A **saga** is a business workflow made of several local transactions. If a later step cannot complete, the workflow may run **compensations**: new actions that counter earlier work where possible. Compensation is not the same as rolling the whole world back in time.

## Why it matters

Independent services often cannot join one atomic database transaction. A saga makes intermediate states and recovery explicit so the system can resume after a crash and tell customers what is pending or finished.

## Everyday analogy

A traveler books a room, pays a deposit, and arranges a transfer. If the transfer fails, the traveler might cancel the room and request a refund. The original booking and refund are both real records, and some actions cannot be fully reversed.

## Follow a booking request

1. Hold a seat and store the workflow ID.
2. Authorize payment using a stable idempotency key.
3. Confirm the booking. If confirmation cannot happen, release the hold and void or refund the payment according to its actual state.
4. Record progress and compensation durably. After a timeout, first determine whether the original step happened before choosing a retry or compensation.

## Worked example

The last hold expires while payment is pending, and the authorization completes afterward. A saga can observe the expired hold, void the authorization if supported, and record “not booked, payment release pending.” It should not say “refunded” until the provider's actual result supports that.

## Decision walkthrough — Review expired hold

A cinema buyer pays after the final hold expires. The booking workflow records that a reversal is required, then sends a void command under a stable ID. If the void succeeds but the worker crashes before saving success, query the provider by that ID on recovery. Retry only when safe. Ten failed voids per minute during a 12-minute outage create 120 cases. At 15 completions per minute with ten new cases still arriving, recovery needs 24 minutes.

```mermaid
flowchart TD
  A["Review expired hold"] --> B{"Authorization already voided?"}
  B -->|Yes| C["Record confirmed release"]
  B -->|No| D["Submit or reconcile void"]
  D --> E{"Provider confirms release?"}
  E -->|Yes| C
  E -->|No| F["Schedule recovery and alert"]
```

**A second domain.** A shop ships a package before a cancellation arrives. A return shipment changes the business state again. It cannot erase the original shipment, so preserve both tracking records and any fees.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
remaining = 120
minutes = 0
while remaining > 0:
    remaining += 10 - 15
    minutes += 1
print(minutes)
```

Expected output

```text
24
```

This assumes constant arrival and service rates. With only ten completions per minute the backlog would never shrink. In Lab 15 locate the compensation transition and identify which data must survive a restart.

## Design tradeoffs and production signals

Design compensations as idempotent forward actions. Consider a **pivot** after which rollback is impractical and later work should be retried to completion. Isolate customer-facing pending states, and test duplicate events, late arrivals and failed compensations. Track workflow age, stuck states, and business reconciliation.

## Practice

An email receipt was sent before the booking later failed. Can compensation erase the email?

<details>
<summary>Worked answer</summary>

No. A correction can be sent when appropriate, but the original action cannot be undone. Prefer issuing receipts after confirmation and keep irreversible effects behind explicit outcome checks.

</details>

## Interview scenario

Why reverse completed actions in dependency order?

<details>
<summary>Worked answer</summary>

A downstream resource may depend on an earlier one. Cancel shipment before releasing items back to inventory. Independent reversals may run concurrently if their effects do not conflict.

</details>

## What to remember

Compensation is a durable business action with its own failure modes and capacity needs.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/compensating-transaction)
