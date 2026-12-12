# Database Replication

[Previous lesson](09-b-tree-and-lsm-tree.md) · [Module index](README.md) · [Next lesson](11-leader-follower-replication.md)

**Before you start.** Understand a committed write and a read of its result.

**Learning objective.** Separate delivery, durability and visibility, then estimate when a lagging copy will catch up.

## What it means

**Replication** keeps copies of database changes on more than one machine. A **replica** is a copy that receives those changes. **Replication lag** is how far a copy trails the writes or their application on another node; the best measurement depends on what a reader needs to observe.

## Why it matters

Copies can reduce downtime after a failure and may serve additional reads. They also introduce a new problem: two people can read different answers at the same time, or a failover can lose recent acknowledged writes under some policies.

## Everyday analogy

A store sends copies of each new order to a second office. If delivery takes time, that office's ledger may miss the latest order. Unlike mailed copies, databases can wait for another copy to acknowledge a change, but then writes may slow down or become unavailable when that copy cannot be reached.

## Follow a booking request

1. The booking writer records a hold and sends a representation of the change to replicas. Engines differ in whether they ship a storage log, row changes, or another form.
2. In an asynchronous arrangement the writer can acknowledge before the replica applies the change. A nearby replica may show the seat as free just after the hold succeeds.
3. For confirmation or a read immediately after a write, read from an appropriate authority or use a verified mechanism that waits for the replica to reach the required version.
4. During failover, establish who is allowed to write, how far the replacement has caught up, and what to do with uncertain attempts.

## Worked example

A replica is 5 seconds behind while the system receives 40 writes/s. At a rough steady rate that's about 200 writes not yet reflected in this replica; the actual set depends on the log position and burst pattern. This is not automatically 200 lost writes: recoverability depends on what was made durable where. A strict acknowledged-write target needs an explicit durability policy.

## Where is the missing ticket?

A cinema customer receives booking B42 and immediately opens My Tickets. The writer has committed B42. A replica may have received the change into memory, saved it to durable storage, or already applied it to the tables used by queries. These milestones answer different questions. A durable change can survive a process restart while still being invisible to a new query.

For a confirmation screen, return the committed result directly or carry a position from the writer. If a replica has applied that position on the same history, start a fresh read there. Otherwise wait briefly or use the writer within its capacity. A stale empty page can prompt a costly duplicate purchase.

With 200 outstanding changes and 40 new changes arriving each second, applying 65 per second reduces the backlog by 25 per second. Recovery takes eight seconds. If application falls to 40, the queue stops shrinking even though the replica stays busy.

**School results.** Grade corrections go to a primary database. Public dashboards may tolerate a short delay. Teachers checking their own corrections need fresh reads. Keep separate recoverable backups because a mistaken deletion can travel to every replica.

```mermaid
flowchart TD
A[Commit booking] --> B[Send change]
B --> C[Replica receives]
C --> D[Persist change]
D --> E[Apply to tables]
F[Open My Tickets] --> G{Required position applied?}
E --> G
G -->|Yes| H[Start fresh replica read]
G -->|No| I[Wait briefly or read writer]
```

## Experiment — Watch the queue drain

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
pending = 200
for second in range(1, 9):
    pending = max(0, pending + 40 - 65)
    print(second, pending)
```

Expected output

```text
1 175
2 150
3 125
4 100
5 75
6 50
7 25
8 0
```

Each line shows elapsed seconds and unapplied changes. Replace 65 with 35 and the queue grows to 240. This simulation treats every change as equal work. One large transaction can make a count-based prediction unreliable.

**[C# lab](../hands-on-labs/csharp/10-postgres-replication/README.md)** — Locate the marker lookup after the interruption. Explain why seeing the marker establishes visibility for that query and why it cannot prove every future write will survive a failure.

## Design tradeoffs and production signals

Use replicas for defined availability or read goals. Synchronous acknowledgement can reduce loss risk under specific failure assumptions, but clarify whether it means received, written durably, or already applied, and how many nodes must agree. Monitor lag, redo backlog, replica read freshness, and failover tests. Replication is not a backup: accidental deletion or corruption can be copied too.

## Practice

A customer sees a successful booking, then their booking list on a replica is empty. Is the booking necessarily lost?

<details>
<summary>Worked answer</summary>

No. The replica may not have applied the confirmed change. Read from the writer or wait until the replica reaches the required version, then distinguish normal lag from a recovery or data issue.

</details>

## Interview scenarios

1. A replica needs to clear 200 changes in four seconds while 40 arrive each second. What rate is required?
2. The dashboard reports zero network lag but customers still see old results. What do you inspect?

<details>
<summary>Worked answers</summary>

1. It must remove 50 old changes plus 40 new ones each second, so plan for at least 90 per second under the model.
2. Compare received and applied positions. Check whether the query uses an old transaction snapshot or an application cache before adding network capacity.

</details>

## Key takeaways

Choose an acknowledgment milestone for recovery and a visibility milestone for reading. Catch-up depends on spare processing capacity.

## References

[Primary reading](https://www.postgresql.org/docs/current/warm-standby.html)
