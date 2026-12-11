# Two-Phase Commit (2PC)

[Previous lesson](11-distributed-transactions.md) · [Module index](README.md) · [Next lesson](13-saga-pattern.md)

## What it means

**Two-phase commit (2PC)** coordinates one commit or abort decision across participating resources. In **prepare**, the coordinator asks whether each participant can commit. A yes vote means the participant records enough state to finish later. In the decision phase, the coordinator records and tells participants the outcome.

## Why it matters

When a business invariant truly requires all participating writes to commit or all roll back, independent local commits are insufficient. 2PC trades coordination, durable recovery and possible blocking for one atomic outcome across participating resources.

## Everyday analogy

Two venue offices prepare related bookings before a coordinator says “complete both” or “cancel both.” Once an office promises it is ready, it cannot give away the held inventory just because it has not heard the result yet.

## Follow a booking request

1. A transaction spans two database resources that explicitly support a compatible prepared-transaction protocol.
2. A coordinator requests prepare. Each resource records its yes/no outcome; prepared participants may retain locks or other state.
3. If all are prepared, the coordinator can durably record commit; a negative vote yields abort under the protocol. It informs participants, retrying delivery after failures.
4. A participant that prepared but cannot learn the decision must resolve it through the protocol or authorized recovery, not invent its own final outcome.

## Worked example

Both resources prepared. The coordinator records commit and sends it to A, then crashes before B sees it. B may remain in doubt and hold resources. On recovery, the coordinator reads the durable decision and tells B to commit. B guessing abort would break atomicity.

## Design tradeoffs and production signals

Use only with compatible resources, a durable coordinator and operational recovery procedures. Keep work short, monitor prepared transaction age and locks, and test failures during both phases. Two-phase commit is not two-phase locking, and it is not by itself a replacement for consensus-based coordination or durable coordinator state.

## Practice

A prepared participant times out while waiting for the coordinator. Why can't it safely roll back on its own?

<details>
<summary>Worked answer</summary>

The coordinator might already have decided commit and informed others. The participant needs to recover the durable decision under the protocol, or it can disagree with participants that already committed.

</details>

[Primary reading](https://www.postgresql.org/docs/current/sql-prepare-transaction.html)
