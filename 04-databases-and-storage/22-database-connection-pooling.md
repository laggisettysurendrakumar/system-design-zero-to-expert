# Database connection pooling

[Previous lesson](21-object-and-blob-storage.md) · [Module index](README.md) · [Next lesson](23-query-optimization.md)

**Before you start.** Convert milliseconds to seconds.

**Learning objective.** Estimate occupied connections and distinguish pool delay from query time.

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

## Decision walkthrough — Borrow connection

At 400 cinema requests per second with one connection held for 50 ms each, steady demand averages 20 connections. Waiting for an external service for another 200 ms while borrowing raises that to 100. Release the connection before unrelated work. If checkout slows, measure time waiting for a connection separately from execution. A larger pool can overload an already busy database.

```mermaid
flowchart TD
  A["Borrow connection"] --> B{"Available immediately?"}
  B -->|Yes| C["Execute and return"]
  B -->|No| D["Wait within deadline"]
  D --> E{"Slot released in time?"}
  E -->|Yes| C
  E -->|No| F["Decline excess work"]
```

**A second domain.** A reporting service runs four long exports. With six shared connections only two remain for interactive requests. Limit exports independently and cancel abandoned work before accepting more.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
rate = 400
for ms in [50,250]:
    print(rate * ms // 1000, end=" ")
```

Expected output

```text
20 100
```

The numbers estimate averages under steady load. They are not safe pool maxima. In the load lab, compare latency during a burst with the same average rate spread evenly.

## Design tradeoffs and production signals

Size against the full deployment including replicas, workers, rolling updates, and administrative access. Track pool wait, leased duration, waiting count, idle sessions, database saturation, and query execution separately. Increasing the pool can make a saturated database slower. Use bounded wait and backpressure instead of letting an unlimited queue hide overload.

## Practice

Database query duration is 8 ms, but a request's database phase is 208 ms. Pool wait is 200 ms. Should indexing be your first experiment?

<details>
<summary>Worked answer</summary>

No. Find why connections stay leased or why demand exceeds the safe budget. Indexing could help if slow queries elsewhere hold leases, but measure lease time and the overall pool/database workload first.

</details>

[Networking & APIs: connection pooling](../02-networking-and-apis/21-connection-pooling.md)

## Interview scenario

Eight API replicas each permit 30 connections. The database allows 200 including 40 reserved. What changes?

<details>
<summary>Worked answer</summary>

The applications could open 240 against a budget of 160. Twenty per replica fits exactly at eight replicas. Leave room for rolling deployments and monitor queue time.

</details>

## What to remember

Budget connections across processes and measure how long each borrower keeps one.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://www.postgresql.org/docs/current/runtime-config-connection.html)
