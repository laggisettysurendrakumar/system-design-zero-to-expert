# Event Sourcing

[Previous lesson](10-cqrs.md) · [Module index](README.md) · [Next lesson](12-multi-region-architecture.md)

## What it means

**Event sourcing** stores the ordered changes to an entity as the authoritative record, rather than only its latest state. Current state is derived by applying those events. A **snapshot** can speed up rebuilding by saving a known intermediate state.

## Why it matters

A booking team may need to explain how a seat went from held to sold to canceled. An authoritative history supports that reasoning, but requires stable event meanings and safe replay for as long as history is used.

## Everyday analogy

A bank statement lists changes instead of only today's balance. You can reconstruct the balance if the history is complete and you understand its units. Not all activity logs are an authoritative statement.

## Follow a booking request

1. Append SeatHeld, BookingConfirmed and BookingCanceled to a booking's event stream only after checking expected version and domain rules.
2. Derive current seat or booking state from the ordered history, optionally starting from a verified snapshot.
3. Build separate read projections where useful. Track lag and replay independently.
4. Suppress external side effects during rebuild. Plan schema evolution, data retention and deletion obligations before claiming events can be kept forever.

## Worked example

A booking snapshot is at version 90, while the event log has version 100. Rebuild by applying versions 91 through 100 rather than all 100 events. If the snapshot schema changes, verify compatibility or rebuild it from the authoritative events. A snapshot is a convenience, not a substitute for the committed log.

## Design tradeoffs and production signals

Use when domain history and reconstructability justify complexity. A simple current-state database and audit trail can be enough for many products. Event sourcing is not merely emitting an event, and CQRS is optional. Monitor append conflicts, projection lag, replay time and version coverage.

## Practice

Two clients append conflicting hold events using expected version 8. What should the event store do?

<details>
<summary>Worked answer</summary>

Accept at most one append at that expected version under a suitable conditional-write rule. The other operation reloads the stream and re-evaluates the domain invariant before deciding whether to retry.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/event-sourcing)
