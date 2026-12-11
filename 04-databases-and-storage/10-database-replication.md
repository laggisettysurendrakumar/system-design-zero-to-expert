# Database Replication

[Previous lesson](09-b-tree-and-lsm-tree.md) · [Module index](README.md) · [Next lesson](11-leader-follower-replication.md)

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

## Design tradeoffs and production signals

Use replicas for defined availability or read goals. Synchronous acknowledgement can reduce loss risk under specific failure assumptions, but clarify whether it means received, written durably, or already applied, and how many nodes must agree. Monitor lag, redo backlog, replica read freshness, and failover tests. Replication is not a backup: accidental deletion or corruption can be copied too.

## Practice

A customer sees a successful booking, then their booking list on a replica is empty. Is the booking necessarily lost?

<details>
<summary>Worked answer</summary>

No. The replica may not have applied the confirmed change. Read from the writer or wait until the replica reaches the required version, then distinguish normal lag from a recovery or data issue.

</details>

[Primary reading](https://www.postgresql.org/docs/current/warm-standby.html)
