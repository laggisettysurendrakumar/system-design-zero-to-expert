# Transaction Isolation Levels

[Previous lesson](17-base-properties.md) · [Module index](README.md) · [Next lesson](19-read-anomalies.md)

## What it means

**Transaction isolation** defines what a transaction can see while other transactions are reading or changing the same database. Higher levels rule out more surprising interactions, sometimes at the cost of extra waiting or aborted work.

## Why it matters

Two shoppers can both read “seat available” before either writes. The database’s visibility rules, combined with a suitable seat constraint, determine which assumptions are safe. Do not assume every transaction behaves as if it ran alone.

## Everyday analogy

Two clerks can consult a ledger together. They might see the latest committed entries every time they look, use a frozen copy for their whole task, or have to redo work if their combined decisions could not have happened one after another. Unlike a paper ledger, the engine can allow overlap while still rejecting unsafe outcomes.

## Follow a booking request

1. At Read Committed, an engine such as PostgreSQL normally gives each statement a new view of committed data. Two statements in one transaction can see different totals.
2. Repeatable Read generally makes reads more stable. In PostgreSQL it gives a fixed snapshot after the first non-control statement and prevents phantoms within that snapshot, but some cross-row rules can still be violated by overlapping writes.
3. Serializable aims for outcomes consistent with an ordering of transactions as though they happened one at a time; a transaction may be aborted and need a retry.
4. For a single seat, prefer a clear invariant with a conditional update or uniqueness constraint. For a rule spanning several seats, verify that code and isolation protect it under concurrency.

## Worked example

An accessible seating rule requires one of two designated seats to remain free until release time. Two transactions both see two free seats and book different ones. They do not overwrite the same row, yet both committing can break the rule. This is **write skew**. A verified serializable transaction or a design that coordinates both decisions through one shared record can protect the rule.

## Design tradeoffs and production signals

Four standard levels are Read Uncommitted, Read Committed, Repeatable Read, and Serializable. Engines can implement stronger behavior than the minimum for a label; PostgreSQL treats Read Uncommitted as Read Committed. Use the weakest level that reliably preserves the business rule with your explicit constraints. Measure lock wait, retries, latency, and aborts. Use bounded retries, rerun the whole transaction after a serialization failure, and keep external effects outside an unsafe retry loop.

## Practice

A service switches to Serializable, but some booking requests now return retryable errors. Does that mean Serializable failed?

<details>
<summary>Worked answer</summary>

No. In engines that detect conflicting schedules, aborting a transaction can be how Serializable preserves correctness. Retry the whole operation using an idempotency key and bounded attempts, then measure how often conflicts occur.

</details>

[Primary reading](https://www.postgresql.org/docs/current/transaction-iso.html)
