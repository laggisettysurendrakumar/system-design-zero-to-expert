# Data Modeling

[Previous lesson](06-wide-column-databases.md) · [Module index](README.md) · [Next lesson](08-indexing.md)

## What it means

**Data modeling** means deciding what information the system must remember, how facts relate to one another, and which rules the stored data must obey. An **entity** is something the system tracks, like an event or seat. An **invariant** is a rule that must always hold, such as “an active seat claim belongs to one customer.”

## Why it matters

A model determines which operations are easy, which rules can be checked reliably, and what happens when the business changes. Picking tables or documents before naming the rules often creates a convenient demo that breaks when people use it at the same time.

## Everyday analogy

Think of designing a paper form for a cinema. Do we record the room, showtime, and seat separately, or write only “A12”? The latter is shorter but ambiguous. A database model also needs to handle competing changes and preserve records for later.

## Follow a booking request

1. List the actors, operations, and required facts. Distinguish a physical seat, a scheduled show, and a claim on that seat for one show.
2. Choose stable IDs. Give each bookable seat the pair `(show_id, seat_id)`, rather than treating A12 as globally unique.
3. Define valid state transitions: available → held → sold, or held → available on expiry. Preserve receipt history separately from a view of current seat state.
4. Decide how to enforce each invariant and sketch actual queries before selecting indexes and storage. Document which read models may lag.

## Worked example

A customer moves from A12 to A13. Two unrelated writes can leave both seats held or neither held if a failure happens between them. Decide the product rule first: if the switch must be all-or-nothing, model it so both updates run in one transaction where possible. If systems cannot share a transaction, define intermediate states and a recovery plan rather than hiding them.

## Design tradeoffs and production signals

Keep stable facts in one authoritative place unless copying them solves a measured read problem. Copying historic receipt values may be intentional: today's seat price shouldn't change yesterday's receipt. Test concurrent updates and ownership boundaries; track consistency repairs, abandoned transitions, and query cost. Change schemas in stages so old and new code can coexist during deployment.

## Practice

A show reschedules, but the customer needs an audit of their original booking confirmation. Should that audit always join to the latest showtime?

<details>
<summary>Worked answer</summary>

No. Preserve the original confirmed time or a reference to a historical version. Separately expose the current showtime. Decide explicitly which records are snapshots and which should reflect the latest truth.

</details>

[Primary reading](https://www.postgresql.org/docs/current/ddl.html)
