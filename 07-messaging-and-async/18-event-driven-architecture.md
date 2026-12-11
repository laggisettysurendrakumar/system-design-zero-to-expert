# Event-Driven Architecture

[Previous lesson](17-poison-messages.md) · [Module index](README.md) · [Next lesson](19-message-schema-evolution.md)

## What it means

In an **event-driven architecture**, parts of the system emit facts about changes, and other parts react to those facts. An event says something happened; a command asks something to happen. Some systems use both.

## Why it matters

Independent teams can respond without adding direct calls to the producer. But the result is spread across services, making ownership, dependencies and recovery harder to see unless they are deliberately designed.

## Everyday analogy

When a cinema confirms a show, it posts a notice. The program desk updates listings and the refreshments team plans staffing independently. Neither should mistake that notice for a guaranteed instruction that another team has already completed its job.

## Follow a booking request

1. Commit the booking in the authoritative service and emit BookingConfirmed reliably using an outbox.
2. Subscribe independent teams, such as receipts, analytics and loyalty. Document who owns each outcome and its deadline.
3. Correlate each event with the booking attempt, schema, version and where appropriate its causal predecessor.
4. Observe downstream success separately. Keep a direct status query or explicit workflow for operations requiring a known result now.

## Worked example

A team adds events for ticket printing and payment and links each to the other indirectly. Repeated events form a cycle and trace volume grows. Give events truthful names, make handlers idempotent, and model intentional transitions with explicit state so each loop has a valid condition and end.

## Design tradeoffs and production signals

Use events for independent reactions and derived views. Choose a simpler direct call for a small operation that requires one immediate answer. Track causal traces, end-to-end lag, duplicate effects and failed subscribers. Design schema evolution, access boundaries and replay before making a topic broadly depended on.

## Practice

Should publishing BookingConfirmed directly commit the seat and guarantee every subscriber finished?

<details>
<summary>Worked answer</summary>

The seat should already have committed before the fact is published. The event delivers that fact; subscriber completion has separate guarantees and must be observed independently.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/event-driven)
