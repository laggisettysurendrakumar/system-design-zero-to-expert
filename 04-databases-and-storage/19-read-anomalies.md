# Dirty Reads, Non-Repeatable Reads and Phantom Reads

[Previous lesson](18-transaction-isolation-levels.md) · [Module index](README.md) · [Next lesson](20-optimistic-and-pessimistic-concurrency.md)

## What it means

A **dirty read** sees a change another transaction has not committed. A **non-repeatable read** sees different committed values when it reads the same row twice. A **phantom read** gets a different set of matching rows when it repeats the same search condition.

## Why it matters

These names help you explain what went wrong and choose a visibility rule. The same count changing twice could be expected in a live dashboard, but unacceptable when a report needs one consistent view.

## Everyday analogy

A librarian may read a penciled entry before it is approved, reread one card after it is replaced, or redo a search and find a newly filed card. Those are three different incidents. The database's rules determine which are permitted.

## Follow a booking request

1. Dirty read: transaction A marks A12 held but has not committed. If B reads that uncommitted state and A rolls back, B saw information that never became official.
2. Non-repeatable read: A reads A12 as free. B commits an update marking A12 held. A rereads the same row and sees held.
3. Phantom read: A lists all holds for a show. B commits a new hold matching that filter. A reruns the identical filter and sees another row.
4. Repeat your tests using two independent database sessions with explicit transaction boundaries; record commit order and isolation settings.

## Worked example

At Read Committed in PostgreSQL, a report counts 30 active holds, then a separate statement lists 31 because a new qualifying hold committed between statements. Neither statement reads dirty data. If count and rows must describe the same snapshot, obtain them in a suitable single statement or use a verified transaction snapshot.

## Design tradeoffs and production signals

Separate observed anomalies from business consequences. A repeating query can change when existing rows begin or cease to match, not just when rows are inserted. A stable snapshot can still permit other anomalies, such as write skew. Track patterns with concurrent tests, transaction retries, and report reconciliation instead of assuming a database error from every changed result.

## Practice

A cashier reads seat A12 twice and sees two values because another cashier committed in between. Another report sees a newly qualifying booking in its repeated filtered query. Which anomaly is which?

<details>
<summary>Worked answer</summary>

The first is a non-repeatable read of the same row. The second is a phantom in the matching set. Neither is dirty because both observations are of committed data.

</details>

[Primary reading](https://www.postgresql.org/docs/current/transaction-iso.html)
