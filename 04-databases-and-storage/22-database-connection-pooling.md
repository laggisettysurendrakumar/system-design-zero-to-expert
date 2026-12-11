# Database connection pooling

[Previous lesson](21-object-and-blob-storage.md) · [Module index](README.md) · [Next lesson](23-query-optimization.md)

## What it means

A **database connection pool** keeps connections open so applications can borrow, use, and return them instead of starting a new network session for every query. A pool also limits how many database connections a process can use at once.

## Why it matters

Opening connections takes time. Keeping too many open or holding them during unrelated work consumes limited database resources. A fast SQL statement can still make a slow request if the app waited for a free connection.

## Everyday analogy

A library has a limited number of study rooms. Reserving an empty room is quick, but if people stay after finishing, others wait. A database pool may reserve connections per process, so several buildings may unknowingly compete for the same rooms.

## Follow a booking request

1. The booking API requests a connection and records how long it waits to borrow one.
2. It opens a short transaction, executes its seat checks and guarded write, and completes or rolls back.
3. It returns the connection in a guaranteed cleanup path, including after timeouts and exceptions.
4. It calls payment or generates a PDF outside the lease unless more database work actually requires it. With an external transaction pooler, verify which session-specific behaviors remain supported.

## Worked example

A database permits 200 sessions. Reserve 40 for administration and other services. Eight identical API processes can each budget up to 20 from the remaining 160, assuming no other borrowers use that budget. During a rolling deployment with twelve processes, 20 each would demand 240. Set a smaller per-process cap, coordinate rollout overlap, or enforce a separate shared budget.

## Design tradeoffs and production signals

Size against the full deployment including replicas, workers, rolling updates, and administrative access. Track pool wait, leased duration, waiting count, idle sessions, database saturation, and query execution separately. Increasing the pool can make a saturated database slower. Use bounded wait and backpressure instead of letting an unlimited queue hide overload.

## Practice

Database query duration is 8 ms, but a request's database phase is 208 ms. Pool wait is 200 ms. Should indexing be your first experiment?

<details>
<summary>Worked answer</summary>

No. Find why connections stay leased or why demand exceeds the safe budget. Indexing could help if slow queries elsewhere hold leases, but measure lease time and the overall pool/database workload first.

</details>

[Networking & APIs: connection pooling](../02-networking-and-apis/21-connection-pooling.md)

[Primary reading](https://www.postgresql.org/docs/current/runtime-config-connection.html)
