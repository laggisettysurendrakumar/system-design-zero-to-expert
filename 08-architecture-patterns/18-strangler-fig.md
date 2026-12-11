# Strangler Fig Pattern

[Previous lesson](17-domain-driven-design.md) · [Module index](README.md) · [Next lesson](19-backend-for-frontend.md)

## What it means

The **Strangler Fig pattern** replaces a legacy system gradually by routing selected capabilities to a new implementation while the remaining capabilities continue to use the old one. A routing layer or compatibility facade keeps the transition manageable.

## Why it matters

Changing everything at once makes faults hard to isolate and rollback difficult. Incremental migration reduces exposure, but both implementations must not claim conflicting authority over the same data.

## Everyday analogy

A theater renovates one wing at a time and directs visitors with signs. Staff can keep the rest open. If two ticket desks both believe they're the only official seller during a move, signs alone won't protect inventory.

## Follow a booking request

1. Put a controlled routing boundary in front of legacy booking routes.
2. Move a low-risk read, such as show listings, and compare outputs before exposing it broadly.
3. For a write migration, define which implementation owns each record, how to catch up data, and how to fence the old writer at cutover.
4. Watch errors and outcomes, retain a real rollback route where safe, and remove the legacy path only after dependencies are gone.

## Worked example

Five percent of listing traffic can go to the new service for comparison. Doing the same for seat writes without dividing authority can double-sell. Route by an ownership key such as event when migrating a writable domain; never mirror real payment effects just to measure the new path.

## Design tradeoffs and production signals

Pick slices with clear ownership and rollback. Routing makes coexistence possible, not correctness automatic. Plan state migration, schema compatibility and observability across both systems. Track migrated paths, mismatch rates, lingering consumers and reversal feasibility.

## Practice

A new booking service writes a schema the old one cannot read. After switching writes, can you promise instant rollback by changing a routing rule?

<details>
<summary>Worked answer</summary>

No. A real rollback requires compatible state or a tested recovery strategy. Verify reversibility before switching production ownership.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/strangler-fig)
