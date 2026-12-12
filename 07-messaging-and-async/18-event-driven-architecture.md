# Event-Driven Architecture

[Previous lesson](17-poison-messages.md) · [Module index](README.md) · [Next lesson](19-message-schema-evolution.md)

**Before you start.** Recognize a command and a past-tense event.

**Learning objective.** Choose the owner of a business fact and trace dependent reactions.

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

## Decision walkthrough — Receive confirmation

Only the cinema booking service confirms a seat. It saves BookingConfirmed alongside the claim. Email, analytics and loyalty each maintain their own progress. If the loyalty handler stops for five minutes at 20 confirmations per second, it owes 6,000 updates. Booking can remain available if the product permits delayed points. Show a pending balance and compare distinct event IDs before declaring recovery.

```mermaid
flowchart TD
  A["Receive confirmation"] --> B{"Local reaction recorded?"}
  B -->|Yes| C["Advance subscriber checkpoint"]
  B -->|No| D["Apply repeat-safe reaction"]
  D --> E{"Durable result?"}
  E -->|Yes| C
  E -->|No| F["Retry this subscriber only"]
```

**A second domain.** A retailer announces OrderPacked. The carrier schedules pickup and the dashboard updates independently. If dispatch requires a verified address, that prerequisite belongs in the dispatch decision. Receiving an event alone does not establish it.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
events = {"B1","B2","B3"}
done = {"email":{"B1","B2","B3"},"points":{"B1"}}
print({k:sorted(events-v) for k,v in done.items()})
```

Expected output

```text
{'email': [], 'points': ['B2', 'B3']}
```

The comparison locates missing effects without resending email. Lab 14 closes the gap between saving the booking and announcing it. Downstream processing still requires independent evidence.

## Design tradeoffs and production signals

Use events for independent reactions and derived views. Choose a simpler direct call for a small operation that requires one immediate answer. Track causal traces, end-to-end lag, duplicate effects and failed subscribers. Design schema evolution, access boundaries and replay before making a topic broadly depended on.

## Practice

Should publishing BookingConfirmed directly commit the seat and guarantee every subscriber finished?

<details>
<summary>Worked answer</summary>

The seat should already have committed before the fact is published. The event delivers that fact; subscriber completion has separate guarantees and must be observed independently.

</details>

## Interview scenario

What if two consumers publish events that trigger each other indefinitely?

<details>
<summary>Worked answer</summary>

Draw the triggering rules and assign ownership of state transitions. Publish only genuine changes, propagate causation IDs and stop cycles before replaying affected events.

</details>

## What to remember

One service owns each business decision. Independent subscribers need their own progress and repair paths.

## Further reading and practice

[C# lab — transactional outbox](../hands-on-labs/csharp/14-transactional-outbox/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/architecture-styles/event-driven)
