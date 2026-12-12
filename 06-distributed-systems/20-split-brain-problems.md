# Split-Brain Problems

[Previous lesson](19-distributed-locks.md) · [Module index](README.md) · [Next lesson](21-clock-skew.md)

**Before you start.** Know how a writer differs from a follower.

**Learning objective.** Recognize two active authorities and plan a safe reunion.

## What it means

**Split brain** is a failure where separate parts of a system independently believe they have authority over the same resource. It often follows lost communication, but a network split alone is not split brain if only one side can make authoritative writes.

## Why it matters

If two writers can accept incompatible decisions, restoring connectivity will not magically undo the promises already made to customers. The important design question is how the system prevents overlapping write authority, not how fast it elects a replacement.

## Everyday analogy

Two branch managers each think they hold the official seat ledger and both sell A12. A lost phone line only creates uncertainty; split brain happens when both managers act as the final authority.

## Follow a booking request

1. Simulate region A becoming unreachable from the coordinator while some customers can still reach A.
2. Use quorum rules or an enforced write fence so region B may take over only when old authority can no longer act.
3. Keep the minority read-only or unavailable for conflicting writes. Mark stale browsing responses appropriately.
4. On reconnection, verify durable history, rebuild stale replicas, and reconcile any service that accepted changes outside the authority boundary.

## Worked example

Three nodes split into groups of two and one. If clients can talk to the isolated node but it cannot prove a quorum or holds an expired fenced authority, it must not commit new bookings. If a bypass write endpoint still accepts its operations, the quorum rule is not protecting that endpoint.

## Decision walkthrough — Restore sales

The cinema’s region A loses its control connection but still accepts some buyer traffic. B is promoted without disabling A. Each confirms A12. Synchronizing the final row will erase one owner while leaving two paid receipts. Freeze affected sales, preserve both histories and match bookings against payment references. Select a single authorized writer, reconcile displaced buyers and rebuild the former writer from verified history.

```mermaid
flowchart TD
  A["Restore sales"] --> B{"Single authority and reconciled history?"}
  B -->|Yes| C["Admit new sales"]
  B -->|No| D["Fence writers and compare receipts"]
  D --> E{"Conflicts resolved?"}
  E -->|Yes| C
  E -->|No| F["Keep affected seats paused"]
```

**A second domain.** A rental company has two offline branches assigning one car. If each independently accepts three overlapping reservations for the same three cars, up to three customers need alternatives. Assign disjoint fleets before offline operation.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
a = {"A12":"Mira","A13":"Dev"}
b = {"A12":"Leela","A14":"Sam"}
conflicts = [k for k in a if k in b and a[k]!=b[k]]
print(conflicts,len(a)+len(b),len({**a,**b}))
```

Expected output

```text
['A12'] 4 3
```

Four promises collapse to three keys. The merge counts lost information and is unsafe as a recovery policy. Lab 10 shows replication. Identify what would prevent both copies from accepting writes during promotion.

## Design tradeoffs and production signals

Use clear ownership boundaries and safe promotion procedures. Track accepted writes by term, rejected stale writes, membership changes and failover reasons. Test asymmetric connectivity and verify inability to write on the old side, not just that the new leader responds. Preserve logs instead of silently choosing a winner if an incident occurred.

## Practice

Can a global DNS switch by itself prevent an old region from writing?

<details>
<summary>Worked answer</summary>

No. Clients can have cached addresses or existing connections, and internal jobs may still reach it. Enforce the write fence at or before the datastore, independently of public routing.

</details>

## Interview scenario

How do you distinguish split brain from an ordinary stale read?

<details>
<summary>Worked answer</summary>

Look for independently acknowledged conflicting writes and overlapping ownership periods. A stale reader may show old data without accepting any new claim.

</details>

## What to remember

Prevent dual authority before promotion and reconcile business promises before reopening.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://raft.github.io/raft.pdf)
