# Multi-Region Architecture

[Previous lesson](11-event-sourcing.md) · [Module index](README.md) · [Next lesson](13-active-active-architecture.md)

## What it means

A **multi-region architecture** runs a service across geographically separate deployment regions. It may route users to a nearby region, keep a recovery region prepared, or divide business ownership across regions.

## Why it matters

Geography can improve latency and resilience, but data, identity, configuration and operations also have to survive regional failures. Running an app in two regions is not enough if both depend on one unavailable database or control plane.

## Everyday analogy

Two theaters in different cities can serve nearby customers. If they sell from a shared ticket ledger, they still need rules for who can change it and how to keep records when the connection between cities fails.

## Follow a booking request

1. Place customer entry points and backend components in two regions.
2. Distinguish nearby reads from authoritative booking writes. Assign event ownership or use an explicit coordination protocol.
3. Design routing, replication and write fencing together. Keep certificates, secrets, and dependencies recoverable in the alternate region.
4. Rehearse a failure and restore traffic in stages; reconcile uncertain payments and bookings before declaring recovery.

## Worked example

A regional failure shifts 800 requests/s to a surviving region serving 500/s. If the surviving region handles 1,000/s at its objective, the combined 1,300/s is unsafe. Reserve headroom, direct only eligible workloads elsewhere, or degrade optional features.

## Design tradeoffs and production signals

Decide based on latency, residency, allowed data loss and restoration time. Avoid synchronized failure through shared control planes or account limits. Track regional user success, replication lag, paid capacity, and actual failover/failback outcomes. A region can be healthy for browsing and unavailable for writes.

## Practice

Does deploying one web server in a second region guarantee bookings can continue after the first region fails?

<details>
<summary>Worked answer</summary>

No. Check identity, data authority, networking, configuration, payment and available capacity. The second server is useful only if its critical dependencies and recovery path work.

</details>

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/design-principles/redundancy)
