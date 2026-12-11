# Leader-Follower Replication

[Previous lesson](10-database-replication.md) · [Module index](README.md) · [Next lesson](12-multi-leader-replication.md)

## What it means

In **leader-follower replication**, one current leader owns writes for a set of data. Followers receive its changes and may serve reads or become eligible to take over. The name describes who accepts writes; it does not say whether replication is synchronous or asynchronous.

## Why it matters

One write authority makes conflicting seat claims easier to reason about. Followers can help with reads and recovery, but a reliable system must prevent the old leader and new leader from both accepting writes after a failure.

## Everyday analogy

A box-office supervisor controls the official reservation ledger and sends copies to other desks. When a deputy takes over, everyone must know which ledger is official. Two supervisors signing separate copies could make incompatible promises.

## Follow a booking request

1. The leader commits a hold using the seat's invariant. Followers receive and apply the change according to the durability configuration.
2. Send reads that can tolerate lag to followers. For booking confirmation or strict read-after-write use the leader or a vetted freshness mechanism.
3. If the leader is unreachable, distinguish failure suspicion from proof it stopped. A failover coordinator selects a replacement and uses a safe mechanism to prevent the previous leader from continuing to write (**fencing**).
4. Rejoin the old node only after reconciling or rebuilding it under the new authority. Use idempotency keys to resolve requests whose results were lost in the transition.

## Worked example

A leader acknowledges a hold under asynchronous settings. The most advanced follower has only applied changes through position 980 while the acknowledged hold is at position 985. Promoting that follower cannot promise the hold is present. Quantify the tolerated gap and define customer reconciliation; do not infer durability simply because a follower exists.

## Design tradeoffs and production signals

Choose this pattern when a single write owner per dataset meets latency and throughput goals. Handle read skew explicitly and test failover and failback with actual traffic. Observe acknowledged replication position, lag, leader-election time, and whether old-leader writes are truly rejected. If correctness requires it, prefer pausing writes to taking an unsafe promotion shortcut.

## Practice

A network partition hides the old leader from the coordinator, but some clients still reach it. Can the coordinator safely promote a follower solely because its health check failed?

<details>
<summary>Worked answer</summary>

No. A failed check is only a loss of visibility. Safe promotion needs the engine or control plane's verified quorum and fencing design, plus a plan for writes that may not have replicated. Otherwise, wait rather than sell conflicting seats.

</details>

[Primary reading](https://www.postgresql.org/docs/current/high-availability.html)
