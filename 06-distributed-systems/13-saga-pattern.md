# Saga Pattern

[Previous lesson](12-two-phase-commit.md) · [Module index](README.md) · [Next lesson](14-choreography-vs-orchestration.md)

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

## Design tradeoffs and production signals

Design compensations as idempotent forward actions. Consider a **pivot** after which rollback is impractical and later work should be retried to completion. Isolate customer-facing pending states, and test duplicate events, late arrivals and failed compensations. Track workflow age, stuck states, and business reconciliation.

## Practice

An email receipt was sent before the booking later failed. Can compensation erase the email?

<details>
<summary>Worked answer</summary>

No. A correction can be sent when appropriate, but the original action cannot be undone. Prefer issuing receipts after confirmation and keep irreversible effects behind explicit outcome checks.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/compensating-transaction)
