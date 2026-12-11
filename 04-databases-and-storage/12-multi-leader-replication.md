# Multi-Leader Replication

[Previous lesson](11-leader-follower-replication.md) · [Module index](README.md) · [Next lesson](13-sharding.md)

## What it means

**Multi-leader replication** allows more than one leader to accept writes for the same logical dataset. The leaders exchange changes. A **conflict** occurs when independent writes cannot both be applied with the intended meaning.

## Why it matters

Multiple writing locations can reduce latency and some dependency on a remote region. They can also create inconsistent customer promises during a network split. Decide which operations are safe to accept independently before turning on local writes.

## Everyday analogy

Two ticket offices can each update a mailing list and exchange edits later. That is more forgiving than both promising the same last seat independently. Unlike paper ledgers, a database can detect or order some conflicts, but it cannot make two incompatible promises both true.

## Follow a booking request

1. Let multiple offices update event descriptions that can tolerate delayed merging.
2. For a shared seat, choose a single write authority per event or use a mechanism that actually coordinates ownership before confirming.
3. Replicate changes with stable event and attempt identifiers. If two versions conflict, apply an explicit product rule or record the conflict for resolution rather than silently losing history.
4. Surface replication delay and repair progress after an outage.

## Worked example

Region A accepts a hold for A12 at 10:00:00 and region B accepts another hold at 10:00:01 while disconnected. “Last write wins” can converge the stored state to one winner, but both customers already saw success. Clock differences can also make wall-clock order unreliable. Preserve the invariant by coordinating claims, assigning disjoint inventory, or refusing to confirm when the authority is unavailable.

## Design tradeoffs and production signals

Good candidates include append-only events with unique IDs or updates with well-defined merge semantics. Poor candidates include shared scarce inventory without coordination. Test conflicts, clock differences, and the maximum time systems diverge. Track replication backlog, conflict frequency and reconciliation outcomes.

## Practice

If each venue owns its own disjoint block of seats, can different venues sell concurrently?

<details>
<summary>Worked answer</summary>

Yes, if only the owner can sell seats in its block and ownership transfers themselves cannot overlap. That is partitioned write authority rather than independent promises for the very same seat.

</details>

[Primary reading](https://www.postgresql.org/docs/current/logical-replication-conflicts.html)
