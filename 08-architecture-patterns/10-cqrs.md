# CQRS

[Previous lesson](09-retry-pattern.md) · [Module index](README.md) · [Next lesson](11-event-sourcing.md)

**Before you start.** Distinguish asking for information from changing it.

**Learning objective.** Design the response when the command succeeds before the query model catches up.

## What it means

**Command Query Responsibility Segregation (CQRS)** separates the model for changing data from the model for reading it. A **command** requests a change; a **query** retrieves information. Separation can be in code alone or use different stores.

## Why it matters

Booking writes need to enforce seat ownership. A read screen may need an aggregate of show details, counts and prices. Designing one representation for both can make business rules or read performance harder than necessary.

## Everyday analogy

A theatre keeps the official ledger for selling tickets and a large simplified display for audiences. Staff update the ledger under strict rules; the display can be designed for convenient reading and may refresh later.

## Follow a booking request

1. Send ReserveSeat to a write model that checks validity and commits the hold.
2. Let a read model provide a view for the show page independent of the seat transaction's schema.
3. If it uses a separate asynchronously updated store, track version and lag. Use the writer or a freshness mechanism for confirmation after purchase.
4. Rebuild and verify the view without replaying emails or payments.

## Worked example

A user buys A12 but the seat map still shows it free for two seconds. That may be acceptable if the display is explicitly approximate and attempts always use the write authority. The user's own booking receipt should be read through a path that respects the confirmation contract.

## Decision walkthrough — Open ticket list

The cinema commits a reservation at version 32. The ticket list still displays version 30. Return the accepted booking ID and version from the command. When the buyer opens the list, compare its progress with 32. If it is behind, briefly wait or show the command result with a pending refresh. Never issue the reservation again to repair the screen. At 40 new changes per second and 60 projected per second, 200 queued changes require ten seconds to clear.

```mermaid
flowchart TD
  A["Open ticket list"] --> B{"Projection includes booking?"}
  B -->|Yes| C["Display current list"]
  B -->|No| D["Wait within refresh budget"]
  D --> E{"Projection caught up?"}
  E -->|Yes| C
  E -->|No| F["Show confirmed booking separately"]
```

**A second domain.** A school records enrollment before updating a dashboard of available courses. The enrollment authority checks capacity. A stale course count can inform browsing but cannot grant the final place.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
written = 32
for projected in [30,31,32,33]:
    print("list" if projected>=written else "receipt",end=" ")
```

Expected output

```text
receipt receipt list list
```

The comparison assumes a shared ordered history. Lab 17 pauses a projection while using a single PostgreSQL database. Observe which table can confirm the hold during the pause.

## Design tradeoffs and production signals

Start with separate command and query code only if it clarifies complexity. Separate stores add propagation, contracts and recovery work. CQRS does not require event sourcing, and event sourcing does not automatically make the read view fresh. Measure read latency, projection lag and write correctness.

## Practice

Is CQRS worth it for a small settings table with two simple reads and one update?

<details>
<summary>Worked answer</summary>

Usually no. Start with one straightforward model unless divergent access needs or complex write rules provide a concrete benefit.

</details>

## Interview scenario

Is a second datastore required for CQRS?

<details>
<summary>Worked answer</summary>

No. Separate command rules and query shapes first. A second store adds deployment, lag and recovery work. Introduce it when the read workload or access pattern warrants that cost.

</details>

## What to remember

Make the command result useful while the read view catches up. Protect business rules on the write side.

## Further reading and practice

[C# lab — cqrs](../hands-on-labs/csharp/17-cqrs/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs)
