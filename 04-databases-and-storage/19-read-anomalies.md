# Dirty Reads, Non-Repeatable Reads and Phantom Reads

[Previous lesson](18-transaction-isolation-levels.md) · [Module index](README.md) · [Next lesson](20-optimistic-and-pessimistic-concurrency.md)

**Before you start.** Know when a transaction commits.

**Learning objective.** Classify a surprising read by checking commit status, row identity and result membership.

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

## Decision walkthrough — Print manifest

A cinema report reads A12 twice. Record the seat ID, returned state and the other session’s commit point. A change from free to held after commit is a non-repeatable read. If the report instead repeats a filter for free seats, A12 leaving that set changes membership. Both observations can come from one update. For a printable manifest, use one snapshot and regenerate the entire report if it fails halfway.

```mermaid
flowchart TD
  A["Print manifest"] --> B{"One consistent snapshot?"}
  B -->|Yes| C["Publish report"]
  B -->|No| D["Discard mixed pages"]
  D --> E{"Fresh snapshot available?"}
  E -->|Yes| C
  E -->|No| F["Defer publication"]
```

**A second domain.** A school roster loses one student and gains another. Both counts are 30. Comparing only totals misses two membership changes. Save the IDs from the same snapshot as the names.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
first = {"A12","A13"}
second = {"A13","A14"}
print(len(first), len(second), sorted(first-second), sorted(second-first))
```

Expected output

```text
2 2 ['A12'] ['A14']
```

The two lists are removed and added IDs. This comparison reveals changed membership but cannot establish whether the writer committed. Use the two connections in Lab 09 to establish that timing.

## Design tradeoffs and production signals

Separate observed anomalies from business consequences. A repeating query can change when existing rows begin or cease to match, not just when rows are inserted. A stable snapshot can still permit other anomalies, such as write skew. Track patterns with concurrent tests, transaction retries, and report reconciliation instead of assuming a database error from every changed result.

## Practice

A cashier reads seat A12 twice and sees two values because another cashier committed in between. Another report sees a newly qualifying booking in its repeated filtered query. Which anomaly is which?

<details>
<summary>Worked answer</summary>

The first is a non-repeatable read of the same row. The second is a phantom in the matching set. Neither is dirty because both observations are of committed data.

</details>

## Interview scenario

Would a repeatable report guarantee that A13 is still free when the buyer clicks?

<details>
<summary>Worked answer</summary>

No. The snapshot describes a past state. Recheck with a conditional claim at purchase time and handle a zero-row update by refreshing availability.

</details>

## What to remember

Compare identities and transaction timing before naming the anomaly.

## Further reading and practice

[C# lab — postgres transaction isolation](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)

[Primary reading](https://www.postgresql.org/docs/current/transaction-iso.html)
