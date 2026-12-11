# Fault Tolerance

[Previous lesson](11-graceful-degradation.md) · [Module index](README.md) · [Next lesson](13-disaster-recovery.md)

## What it means

**Fault tolerance** is a system's ability to continue providing a specified service when some components fail. It is always about a defined fault model and a defined level of service, not protection against everything.

## Why it matters

Real systems lose instances, storage or links. Redundancy and isolation can protect users, but duplicated parts that fail together may not provide the safety the design assumes.

## Everyday analogy

A cinema keeps a second printer. It helps if one printer breaks, but not if both share a failed power outlet or run out of the same paper.

## Follow a booking request

1. Identify what a booking service must tolerate, such as one instance failure without losing confirmed reservations.
2. Place replicas across independent failure domains where possible and ensure shared state is durable.
3. Route around failures and verify the remaining capacity and authority for writes.
4. Exercise the failure under representative load and observe end-to-end outcomes and data integrity.

## Worked example

Three zones handle 500 requests/s each at the target. Losing one leaves at most about 1,000/s at the same measured conditions. Normal load of 1,200/s needs scaling or degraded mode even if every request can technically be routed to the surviving zones.

## Design tradeoffs and production signals

Design for realistic correlated failures and validate recovery and failback. Track health, redundant capacity, replication, and customer success after failure. Redundancy does not protect against a bad shared deployment; include isolation and rollback.

## Practice

Two instances run on the same host. What failure are they unlikely to tolerate?

<details>
<summary>Worked answer</summary>

Loss of the host or its shared networking/power can remove both. Process redundancy can help against an individual crash but does not provide host-level independence.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/design-principles/redundancy)
