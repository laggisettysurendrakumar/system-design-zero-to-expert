# Leader Election

[Previous lesson](06-quorum.md) · [Module index](README.md) · [Next lesson](08-consensus.md)

**Before you start.** Recall how a majority works.

**Learning objective.** Distinguish winning an election from protecting an external write.

## What it means

**Leader election** selects a participant to coordinate work for a period or term. A **term** is a numbered leadership era in protocols such as Raft. A **fencing token** is an authority marker a downstream system can check to reject work from an older leader.

## Why it matters

If two computers think they own the same booking writes, both might accept incompatible work. Electing a new leader is helpful only when obsolete leaders cannot continue making valid changes.

## Everyday analogy

A shift supervisor receives a badge for the current shift. Picking a replacement is not enough if the old badge still opens the official ledger. Real systems can compare a new authority marker against the latest marker they have accepted.

## Follow a booking request

1. The booking cluster misses leader heartbeats. Treat this as suspicion, not proof that the leader is dead.
2. Candidates follow the election protocol, requesting votes for a new term. A majority decision is common but not universal.
3. The replacement proves authority to write. If it calls an outside datastore or resource, that resource must enforce any fencing condition itself.
4. When the prior leader reconnects, it learns the higher term and stops acting as leader; clients retry uncertain attempts safely.

## Worked example

A pause lasts longer than the election timeout. Other participants elect term 8 while old leader term 7 resumes and tries a delayed update. If the destination records that term 8 already acted and rejects term 7, the stale action cannot overwrite it. A token that no destination checks gives no protection.

## Decision walkthrough — Receive schedule update

A cinema runs five scheduling workers. A network break leaves two with yesterday’s leader and three able to elect a replacement. The old process still has credentials to edit the screening list. Before enabling the replacement, register its higher ownership number at the destination. Compare that number inside the same atomic operation as each edit. A check performed by the worker before it pauses cannot protect a later write. If ownership cannot be established, pause edits and keep the last published schedule visible.

```mermaid
flowchart TD
  A["Receive schedule update"] --> B{"Current ownership number?"}
  B -->|Yes| C["Apply guarded edit"]
  B -->|No| D["Check durable authority"]
  D --> E{"Validated newer owner?"}
  E -->|Yes| C
  E -->|No| F["Reject stale edit"]
```

**A second domain.** A warehouse elects one conveyor scheduler. A paused scheduler can wake up after a replacement issues instructions. The controller must reject obsolete instructions even when they arrive through a healthy connection.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
epoch = 7
accepted = []
for issued in [7,8,7,8]:
    if issued >= epoch:
        epoch = issued
        accepted.append(issued)
print(accepted)
```

Expected output

```text
[7, 8, 8]
```

The third message arrives late. The model assumes only legitimate authorities can issue numbers and the destination remembers its maximum after restart. Lab 10 demonstrates replication. Identify the extra control needed to exclude an old primary.

## Design tradeoffs and production signals

Use an established consensus or lock/lease service for critical authority. Tune election timeouts against normal latency and pauses, but do not rely on timing alone for correctness. Measure term churn, election duration, rejected stale writes, and client-visible failover errors.

## Practice

A health probe says the previous leader is unreachable. Why is that not enough to hand the booking ledger to any other node?

<details>
<summary>Worked answer</summary>

The probe can't tell shutdown from network isolation. Use arbitration plus an enforced way to stop the previous leader's writes, and check the replacement has the necessary committed state.

</details>

## Interview scenario

Would a shorter election timeout always improve availability?

<details>
<summary>Worked answer</summary>

It reduces suspicion delay but increases unnecessary elections during pauses. Measure heartbeat delays and the duration of lost write availability together. Test a paused leader returning after replacement.

</details>

## What to remember

Election chooses a coordinator. Enforce its authority wherever delayed actions can change state.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://raft.github.io/raft.pdf)
