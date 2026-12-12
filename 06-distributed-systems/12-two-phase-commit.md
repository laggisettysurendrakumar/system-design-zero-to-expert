# Two-Phase Commit (2PC)

[Previous lesson](11-distributed-transactions.md) · [Module index](README.md) · [Next lesson](13-saga-pattern.md)

**Before you start.** Distinguish preparing a change from committing it.

**Learning objective.** Choose the safe action for a participant that has voted yes but lacks a final decision.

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

## Decision walkthrough — Recover prepared participant

Two cinema databases manage seats and vouchers. Both prepare. The voucher database can no longer unilaterally spend that voucher elsewhere. If the coordinator stops after recording commit, a waiting participant must recover the recorded decision. A missing reply cannot distinguish that situation from an undecided transaction. At 20 new prepared transactions per second, a 30-second interruption could leave 600 waiting if intake continues. Bound new work and inspect the oldest prepared transaction first.

```mermaid
flowchart TD
  A["Recover prepared participant"] --> B{"Durable final decision known?"}
  B -->|Yes| C["Apply recorded outcome"]
  B -->|No| D["Contact decision authority"]
  D --> E{"Verified decision recovered?"}
  E -->|Yes| C
  E -->|No| F["Remain prepared and alert"]
```

**A second domain.** Two inventory ledgers transfer stock between depots. A prepared debit cannot guess abort while a credit might already have committed. A shared recovery procedure must identify both records by one transaction ID.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
def recover(decision):
    return decision if decision in ("commit","abort") else "wait"
print([recover(x) for x in [None,"commit","abort"]])
```

Expected output

```text
['wait', 'commit', 'abort']
```

The function models an already prepared participant. Before voting yes it could refuse the operation. Lab 15 shows a contrasting saga whose local actions have already committed when compensation begins.

## Design tradeoffs and production signals

Use only with compatible resources, a durable coordinator and operational recovery procedures. Keep work short, monitor prepared transaction age and locks, and test failures during both phases. Two-phase commit is not two-phase locking, and it is not by itself a replacement for consensus-based coordination or durable coordinator state.

## Practice

A prepared participant times out while waiting for the coordinator. Why can't it safely roll back on its own?

<details>
<summary>Worked answer</summary>

The coordinator might already have decided commit and informed others. The participant needs to recover the durable decision under the protocol, or it can disagree with participants that already committed.

</details>

## Interview scenario

A participant votes no. Can the coordinator commit after every other vote is yes?

<details>
<summary>Worked answer</summary>

No. Atomic commitment requires all participants to prepare successfully. Record abort and deliver that decision to prepared participants, retrying notifications after recovery.

</details>

## What to remember

A yes vote is a promise to obey the eventual decision. Plan for waiting resources as well as successful commits.

## Further reading and practice

[C# lab — saga pattern](../hands-on-labs/csharp/15-saga-pattern/README.md)

[Primary reading](https://www.postgresql.org/docs/current/sql-prepare-transaction.html)
