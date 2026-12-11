# Distributed Locks

[Previous lesson](18-deduplication.md) · [Module index](README.md) · [Next lesson](20-split-brain-problems.md)

## What it means

A **distributed lock** coordinates access to a resource among processes on different machines. A **lease** is permission that expires. A **fencing token** is an ordered number the protected destination uses to reject operations from older lease holders.

## Why it matters

Two workers can both believe they should run a critical task. A coordinator can grant one lease at a time, but a paused worker can wake after its lease has expired and still send an old request. Preventing that stale action takes more than checking the lock service.

## Everyday analogy

A venue gives staff timed access cards. An employee can hold an expired card even after a replacement arrives; the door has to enforce which card is current. For software writes, that enforcement belongs at the destination.

## Follow a booking request

1. A maintenance worker gets a lease to rebuild a public seat-map version and receives token 41.
2. It pauses. The lease expires; another worker gets token 42 and publishes its newer result.
3. The old worker resumes with token 41. The destination compares tokens and rejects the stale write because it has already accepted 42.
4. For guaranteeing ownership of a seat itself, first consider a guarded database update or uniqueness rule rather than a separate external lock.

## Worked example

A ten-second lease provides time for normal work. If garbage collection pauses a process for 12 seconds, its timer or previous observation is not proof of ongoing authority. Lease renewal can improve liveness but cannot retroactively make a delayed write safe; use fencing or a different verified invariant.

## Design tradeoffs and production signals

Use a mature coordination service and verify how tokens are durable and ordered across failover. Restrict token scope to the protected resource. Track acquisition latency, timeouts, expired leases, fenced rejections and work that outlives its window. A lock without enforcement at the actual write boundary is not a proof of correctness.

## Practice

A stale holder can still call a third-party API that ignores fencing tokens. Is the lease alone sufficient to prevent duplicate side effects there?

<details>
<summary>Worked answer</summary>

No. Use a supported idempotent API, a trusted proxy that enforces ownership, or a different workflow with reconciliation. Do not assume coordination in one system transfers automatically to another.

</details>

[Primary reading](https://etcd.io/docs/v3.5/dev-guide/api_concurrency_reference_v3/)
