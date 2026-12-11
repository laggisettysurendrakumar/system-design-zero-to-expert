# Split-Brain Problems

[Previous lesson](19-distributed-locks.md) · [Module index](README.md) · [Next lesson](21-clock-skew.md)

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

## Design tradeoffs and production signals

Use clear ownership boundaries and safe promotion procedures. Track accepted writes by term, rejected stale writes, membership changes and failover reasons. Test asymmetric connectivity and verify inability to write on the old side, not just that the new leader responds. Preserve logs instead of silently choosing a winner if an incident occurred.

## Practice

Can a global DNS switch by itself prevent an old region from writing?

<details>
<summary>Worked answer</summary>

No. Clients can have cached addresses or existing connections, and internal jobs may still reach it. Enforce the write fence at or before the datastore, independently of public routing.

</details>

[Primary reading](https://raft.github.io/raft.pdf)
