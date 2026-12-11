# Database Transactions

[Previous lesson](14-partitioning.md) · [Module index](README.md) · [Next lesson](16-acid-properties.md)

## What it means

A **transaction** groups database operations into one unit of work. A **commit** asks the database to make the unit's changes permanent under its configured durability guarantees. A **rollback** gives up its uncommitted changes. How concurrent transactions see and affect one another depends on the isolation level.

## Why it matters

Booking often changes several records together. Without a transaction, a service crash could mark a seat held but fail to create the hold record. A good transaction boundary reflects the promise the product wants to make.

## Everyday analogy

A cashier writes the seat claim and the receipt record, then stamps the batch accepted. If the batch fails before acceptance, neither entry should count. The picture stops at the boundary: a bank payment already completed elsewhere is not erased by tearing up the local receipt.

## Follow a booking request

1. Start a transaction and attempt to mark the chosen seat held only if it is available.
2. Check the write result. If no seat was claimed, roll back and return an availability conflict.
3. Insert the hold record and commit. If insertion fails, roll back the seat update too.
4. If the client loses the commit response, retry via the original unique attempt ID or query the known outcome instead of assuming the transaction rolled back.

## Worked example

A payment API takes two seconds on a bad day. Calling it while the seat row is locked can block the next writer for most of those two seconds. Prefer a short database transaction to create a time-bounded hold, then call the external payment outside that lock, then finalize with a guarded write and a clear reconciliation path.

## Design tradeoffs and production signals

Transactions do not make all race patterns safe under every isolation level. Express important constraints in the database, retry only retriable transaction failures and design retries to be safe. Monitor transaction duration, rolled-back work, lock waits, conflict errors, and uncertainty after timeouts. Test failure before, during, and after commit.

## Practice

A transaction inserts a hold and updates seat state. Halfway through, an insert fails. Should the service issue a separate “release seat” update?

<details>
<summary>Worked answer</summary>

Normally no. Roll back the original transaction so its uncommitted update disappears. A separate release can be wrong if ownership has changed; use distinct compensation only when a prior independent action actually committed.

</details>

[Primary reading](https://www.postgresql.org/docs/current/tutorial-transactions.html)
