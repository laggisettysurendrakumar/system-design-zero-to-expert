# SQL vs NoSQL

[Module index](README.md) · [Next lesson](02-relational-databases.md)

## What it means

A **database** keeps data so applications can find and change it later. **SQL** is a language commonly used with relational databases, which organize data into tables with explicit relationships. **NoSQL** is a broad label for other data models, such as documents, keys and values, graphs, and wide columns. It is not a single technology or a promise about speed or consistency.

## Why it matters

The shape of your data and your important operations affect both correctness and cost. A booking needs to keep promises such as “only one customer can hold this seat at a time.” A catalog might care more about fetching a whole event page in one read. Start with those requirements instead of choosing by popularity.

## Everyday analogy

A library could keep separate lists for books, borrowers, and loans and connect them by IDs. Or it could keep one folder containing an event and most of the details needed to display it. Both organize information. The first makes shared facts easy to update in one place; the second makes a common read convenient, but copies can go stale.

## Follow a booking request

1. List the operations: find events, read seating, claim a seat, and retrieve a customer's bookings.
2. For claiming a seat, identify the invariant: at most one current claim for each event and seat. A relational transaction with a guarded update or uniqueness rule is a straightforward starting point. A NoSQL engine can also enforce the invariant if it offers the necessary conditional writes or transactions in the chosen data model.
3. For the catalog, consider a document or a generated view containing title, venue, and performers. Specify how updates get into that view.
4. Start with one engine if it meets your needs. Adding a second introduces another migration, access policy, backup, and recovery process.

## Worked example

Imagine 2,000 catalog reads and 20 seat claims each second. These rates alone don't pick an engine. First specify the read query, expected result size, acceptable staleness, and the write conflict rule. A relational tables-and-indexes baseline might handle both. If the catalog read remains the bottleneck, measure a precomputed view before taking on a new datastore.

## Design tradeoffs and production signals

Compare actual query shapes, guarantees, and operational costs. Relational engines can store flexible fields, and some NoSQL engines support schema validation and transactions. Neither label tells you how a replica behaves or whether an operation can span partitions. Measure query tail latency, write conflicts, replication delay, and restore time under realistic workloads.

## Practice

Your catalog team expects event attributes to vary by event type, but the booking team needs strict seat ownership. Must the teams use two databases?

<details>
<summary>Worked answer</summary>

No. Start by checking whether a relational engine can store flexible catalog attributes while enforcing ownership on its structured tables. Split only if performance, ownership, scale, or recovery requirements justify the extra moving parts.

</details>

[Primary reading](https://www.postgresql.org/docs/current/tutorial.html)
