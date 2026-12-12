# Bulkhead

[Previous lesson](07-timeout.md) · [Module index](README.md) · [Next lesson](09-retry-pattern.md)

**Before you start.** Understand worker slots and waiting queues.

**Learning objective.** Reserve enough capacity for bookings when reports saturate the service.

## What it means

A **bulkhead** separates resources so one overloaded operation cannot consume everything other operations need. Separate queues, connection pools, worker limits, or service instances can all implement bulkheads.

## Why it matters

Without isolation, optional reports can use the same threads or database connections as checkout. A failure of one feature then spreads to healthy parts of the product.

## Everyday analogy

A ship has sealed compartments so a leak floods one compartment rather than all of them. A shared door left open between compartments defeats the design, much like a common saturated database can bypass app-level isolation.

## Follow a booking request

1. Separate interactive booking workers from report generation workers.
2. Give each a bounded queue and dependency budget. Allow reports to slow or reject before they take booking capacity.
3. Verify shared dependencies: distinct app queues still contend if both make expensive requests to the same database without a budget.
4. Load test a slow-report incident and measure booking latency and success while reports degrade.

## Worked example

A shared pool has 40 connections. Reporting holds all 40 and blocks checkout. Reserving 25 for checkout and capping reports at 15 preserves app-side checkout capacity. If the database CPU still saturates under 15 heavy reports, query isolation or a separate reporting replica may also be required.

## Decision walkthrough — Request report

The cinema has 40 workers. A reporting surge occupies 38 and leaves only two for reservations. Separate pools of 30 interactive workers and ten report workers protect checkout. At 100 ms per booking, 30 slots can theoretically finish 300 per second if no other bottleneck intervenes. The cost is idle capacity when demand favors reports. Bound the report queue and return a job status instead of blocking a checkout worker while a report waits.

```mermaid
flowchart TD
  A["Request report"] --> B{"Report slot free?"}
  B -->|Yes| C["Start report in isolated pool"]
  B -->|No| D["Queue within report deadline"]
  D --> E{"Slot released before deadline?"}
  E -->|Yes| C
  E -->|No| F["Defer report with status"]
```

**A second domain.** A hospital appointment portal separates public appointment searches from staff exports. If both pools share a small connection pool, the export can still starve searches. Budget connections as well as threads.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for reports in [5,20,38,40]:
    shared = 40-reports
    isolated = 30
    print((shared,isolated),end=" ")
```

Expected output

```text
(35, 30) (20, 30) (2, 30) (0, 30)
```

The first pair exposes the cost of reserving report slots when traffic is light. In Lab 23 run separate workload categories and compare checkout latency while reports increase.

## Design tradeoffs and production signals

Use around priority paths or noisy work. Reserved capacity can sit unused while another pool is overloaded, so allocate against priority and measured demand. Track utilization and saturation per pool, queue age and shared bottlenecks. Pair with timeouts and backpressure.

## Practice

Reports are capped separately, but checkout still slows on a reporting surge. What would you inspect?

<details>
<summary>Worked answer</summary>

Look below the worker pool: database CPU or locks, shared storage, network, and rate limits. A bulkhead only protects the resources that are really isolated.

</details>

## Interview scenario

A slow vendor consumes every outbound socket. Would separate queues fix it?

<details>
<summary>Worked answer</summary>

Separate queues help admission but cannot protect exhausted sockets. Set independent connection or concurrency budgets and deadlines for each dependency, then test one vendor becoming unresponsive.

</details>

## What to remember

Isolate the resource that actually runs out and quantify idle capacity as well as protection.

## Further reading and practice

[C# lab — k6 load testing](../hands-on-labs/csharp/23-k6-load-testing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/bulkhead)
