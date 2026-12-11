# Bulkhead

[Previous lesson](07-timeout.md) · [Module index](README.md) · [Next lesson](09-retry-pattern.md)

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

## Design tradeoffs and production signals

Use around priority paths or noisy work. Reserved capacity can sit unused while another pool is overloaded, so allocate against priority and measured demand. Track utilization and saturation per pool, queue age and shared bottlenecks. Pair with timeouts and backpressure.

## Practice

Reports are capped separately, but checkout still slows on a reporting surge. What would you inspect?

<details>
<summary>Worked answer</summary>

Look below the worker pool: database CPU or locks, shared storage, network, and rate limits. A bulkhead only protects the resources that are really isolated.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/patterns/bulkhead)
