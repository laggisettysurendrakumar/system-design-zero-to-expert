# Leader-Follower Replication

[Previous lesson](10-database-replication.md) · [Module index](README.md) · [Next lesson](12-multi-leader-replication.md)

**Before you start.** Recall the difference between receiving and applying a change.

**Learning objective.** Decide whether a follower can take over without creating two writers or losing an acknowledged booking.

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

## Can the cinema safely reopen checkout?

Return to the follower at position 980. Ask how far its durable log extends. If it has saved every change through 985, it may be able to replay those entries before opening checkout. If the log stops at 982, three numbered entries remain unaccounted for in this simplified example. A real byte offset does not count bookings.

A leader that stops responding to the monitor might still serve buyers on another network. Before a replacement accepts claims, prevent the previous leader from committing. This is called fencing. One design uses an increasing ownership number enforced by the storage layer. A process using an obsolete number cannot change inventory even if a client still connects to it.

Suppose detection takes 12 seconds, fencing takes 8, replay takes 15 and rerouting takes 5 in sequence. That is 40 seconds before traffic resumes. At 30 checkout attempts per second, 1,200 attempts may need a pending page or retry guidance. Reconcile uncertain booking IDs before offering those seats again.

**Warehouse dispatch.** One coordinator assigns loading bays. A standby must recover existing assignments before issuing new ones. Drivers may still carry instructions from the former coordinator. Verify the assignment ID at the gate before sending a second truck to the same bay.

```mermaid
flowchart TD
A[Leader unreachable] --> B{Old writer fenced?}
B -->|No| C[Keep checkout paused]
B -->|Yes| D[Inspect durable history]
D --> E{Required records recoverable?}
E -->|No| F[Recover missing history]
E -->|Yes| G[Replay and verify]
G --> H[Enable new writer]
```

## Experiment — Test two promotion candidates

Predict the output, save the code as `demo.py` and run `python3 demo.py`.

```python
required = 985
for fenced, durable in [(False,985), (True,982), (True,985)]:
    applied = 980
    if fenced:
        applied = durable
    print(fenced, applied, fenced and applied >= required)
```

Expected output

```text
False 980 False
True 982 False
True 985 True
```

The last column models permission to open writes under a strict recovery target. The simulation assumes a known required position, continuous history and successful replay. During an outage the latest acknowledged position may be unknown. A promotion policy needs evidence from its acknowledgment protocol.

**[C# lab](../hands-on-labs/csharp/10-postgres-replication/README.md)** — Observe the standby catching up. List the missing steps for a promotion drill, including fencing, verifying history and redirecting clients.

## Design tradeoffs and production signals

Choose this pattern when a single write owner per dataset meets latency and throughput goals. Handle read skew explicitly and test failover and failback with actual traffic. Observe acknowledged replication position, lag, leader-election time, and whether old-leader writes are truly rejected. If correctness requires it, prefer pausing writes to taking an unsafe promotion shortcut.

## Practice

A network partition hides the old leader from the coordinator, but some clients still reach it. Can the coordinator safely promote a follower solely because its health check failed?

<details>
<summary>Worked answer</summary>

No. A failed check is only a loss of visibility. Safe promotion needs the engine or control plane's verified quorum and fencing design, plus a plan for writes that may not have replicated. Otherwise, wait rather than sell conflicting seats.

</details>

## Interview scenarios

1. Does choosing the fastest responding follower guarantee freshness?
2. The former leader returns with extra records. Should it immediately accept traffic?

<details>
<summary>Worked answers</summary>

1. No. Response latency measures reachability. Compare durable progress on the correct history and verify that replay can complete within the recovery target.
2. Keep it isolated. Preserve the divergent history for reconciliation, resolve uncertain customer outcomes and rebuild it from the current authority before rejoining as a follower.

</details>

## Key takeaways

Failover needs exclusive ownership and sufficient history. Budget time for each transition and test the old leader’s return.

## References

[Primary reading](https://www.postgresql.org/docs/current/high-availability.html)
