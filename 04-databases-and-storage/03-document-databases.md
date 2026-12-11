# Document Databases

[Previous lesson](02-relational-databases.md) · [Module index](README.md) · [Next lesson](04-key-value-databases.md)

## What it means

A **document database** stores records as structured documents, commonly with fields, lists, and nested objects. A **collection** groups documents of a related kind. **Embedding** keeps related information inside one document; **referencing** stores an ID that points to another document.

## Why it matters

A document can match what a screen typically reads. An event page might need title, venue, schedule, and performer names together. Fetching one document can be convenient, but putting everything in it can make independent updates and large lists harder to manage.

## Everyday analogy

A travel folder holds tickets, the hotel address, and a packing list. It is easy to take the whole folder. If every traveler copies the same hotel details, a change can leave old copies around. A database can validate the folder's shape, but it doesn't decide which copies must be updated.

## Follow a booking request

1. Put bounded display data, such as a small selected cast list or show metadata, in an event document.
2. Keep fast-changing holds and unbounded activity in separate records, with a stable event reference. Don't build a single growing array containing every hold for a popular concert.
3. Distinguish authoritative fields from copies. For example, a projected display count can lag, but the final hold operation reads and updates the authoritative seat state.
4. Prefer operations that can update related fields together when possible. Verify exactly what the database makes atomic: a single MongoDB document write is atomic, while separate documents require additional coordination when they must change together.

## Worked example

A concert starts with 5,000 seats and could accumulate 50,000 hold attempts. Embedding a summary and the venue in one document helps the event page, but embedding every attempt makes that same document a hotspot and grows it on every request. Store attempts by event or seat as separate records, index the important lookups, and compute a compact summary only if readers need it.

## Design tradeoffs and production signals

Embed when data is small, is read together, and has the same lifecycle. Reference when independently updated, shared, or potentially unbounded. Flexibility is not “no schema”: define validation and migrations, and decide which fields readers can assume are present. Monitor document size, write contention, query latency, and how long derived data stays behind its source.

## Practice

An event page copies venue accessibility details into 300 event documents. A lift closes. Which design issue must the team address?

<details>
<summary>Worked answer</summary>

It needs a clear source of truth and a freshness rule for copies. If visitors need current accessibility information, read it from the venue record or reliably update the copies and observe propagation delay. Fast reads are not worth giving people stale accessibility information.

</details>

[Primary reading](https://www.mongodb.com/docs/manual/data-modeling/best-practices/)
