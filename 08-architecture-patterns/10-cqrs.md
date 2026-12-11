# CQRS

[Previous lesson](09-retry-pattern.md) · [Module index](README.md) · [Next lesson](11-event-sourcing.md)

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

## Design tradeoffs and production signals

Start with separate command and query code only if it clarifies complexity. Separate stores add propagation, contracts and recovery work. CQRS does not require event sourcing, and event sourcing does not automatically make the read view fresh. Measure read latency, projection lag and write correctness.

## Practice

Is CQRS worth it for a small settings table with two simple reads and one update?

<details>
<summary>Worked answer</summary>

Usually no. Start with one straightforward model unless divergent access needs or complex write rules provide a concrete benefit.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs)
