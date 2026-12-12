# Transaction Isolation Levels

[Previous lesson](17-base-properties.md) · [Module index](README.md) · [Next lesson](19-read-anomalies.md)

**Before you start.** Know how two transactions can read before either writes.

**Learning objective.** Explain why a stable snapshot can still permit write skew and choose a conflict strategy.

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

## How two correct-looking checks break one rule

The cinema must retain one accessible seat until release time. Transaction A reads A12 and A13 as free. Transaction B reads the same pair before A commits. Each reasons that taking one leaves one. A updates A12 and B updates A13. A unique key on each seat accepts both writes because they touch different keys. The shared rule concerns the set.

Under PostgreSQL Read Committed, a fresh statement may observe another commit, but both checks can still run too early. Repeatable Read gives a stable transaction snapshot and can still permit this pattern. Serializable execution must produce an outcome consistent with some serial order. If both buyers run the check inside their transactions, the second in any serial order would see just one free seat and decline.

One alternative is a shared guard row per show. Acquire it before reading the count under Read Committed and require every relevant writer to follow the protocol. At 25 ms holding this lock per decision, one show can sustain at most about 40 serialized decisions per second before overhead. Different shows can use different guards.

**Staff scheduling.** Two people are on call. Each may leave only while someone else remains. Updating different employee records creates the same risk. Coordinate on the shift or use serializable transactions and retry failed decisions with fresh data.

```mermaid
flowchart TD
A[Start transaction] --> B[Read eligible seats]
B --> C{More than one free?}
C -->|No| D[Decline reservation]
C -->|Yes| E[Claim selected seat]
E --> F{Serializable commit succeeds?}
F -->|Yes| G[Confirm booking]
F -->|Serialization failure| H[Roll back and check retry budget]
H -->|Budget remains| A
H -->|Exhausted| I[Return temporary failure]
```

## Experiment — Replay two possible schedules

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
for simultaneous in [True, False]:
    free = {"A12", "A13"}
    initial = free.copy()
    for seat in ["A12", "A13"]:
        view = initial if simultaneous else free.copy()
        if len(view) > 1 and seat in view:
            free.remove(seat)
    print(simultaneous, sorted(free))
```

Expected output

```text
True []
False ['A13']
```

The first schedule gives both decisions the original snapshot. The second checks again after the first claim. This deterministic model illustrates the outcomes without implementing a database isolation engine. A real serialization failure requires retrying the entire transaction, including its reads. Keep external notifications outside failed attempts and deduplicate them by booking ID.

**[C# lab](../hands-on-labs/csharp/09-postgres-transaction-isolation/README.md)** — Identify the two reads and the intervening commit in the lab. Sketch the two different seat updates needed to turn that visibility experiment into a write-skew test.

## Design tradeoffs and production signals

Four standard levels are Read Uncommitted, Read Committed, Repeatable Read, and Serializable. Engines can implement stronger behavior than the minimum for a label; PostgreSQL treats Read Uncommitted as Read Committed. Use the weakest level that reliably preserves the business rule with your explicit constraints. Measure lock wait, retries, latency, and aborts. Use bounded retries, rerun the whole transaction after a serialization failure, and keep external effects outside an unsafe retry loop.

## Practice

A service switches to Serializable, but some booking requests now return retryable errors. Does that mean Serializable failed?

<details>
<summary>Worked answer</summary>

No. In engines that detect conflicting schedules, aborting a transaction can be how Serializable preserves correctness. Retry the whole operation using an idempotency key and bounded attempts, then measure how often conflicts occur.

</details>

## Interview scenarios

1. Would locking only the selected seat solve this case?
2. What should happen if the retry sees one free seat?

<details>
<summary>Worked answers</summary>

1. No. Each buyer can acquire a different lock. Coordinate through a shared guard or lock the relevant existing rows in a consistent order and recheck the condition.
2. Decline under the rule even though the requested seat may still be free. A successful retry means a correct decision, which may differ from the original attempt.

</details>

## Key takeaways

Choose isolation for the rule that spans the data. Test the dangerous interleaving and repeat every decision after an abort.

## References

[Primary reading](https://www.postgresql.org/docs/current/transaction-iso.html)
