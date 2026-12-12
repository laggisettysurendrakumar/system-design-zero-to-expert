# Multi-Region Architecture

[Previous lesson](11-event-sourcing.md) · [Module index](README.md) · [Next lesson](13-active-active-architecture.md)

**Before you start.** Understand a region as a separate deployment location.

**Learning objective.** Distinguish regional traffic recovery from data recovery.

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

## Decision walkthrough — Route regional checkout

Two cinema regions each serve 450 requests per second and can sustain 700. If one fails, the survivor faces 900. Defer 250 optional reads per second to leave 650. That helps only if required data, credentials and downstream services also work there. Test a real booking lookup and a guarded write before restoring checkout. Keep unresolved attempts under their original IDs to avoid issuing duplicate tickets.

```mermaid
flowchart TD
  A["Route regional checkout"] --> B{"Capacity and writer verified?"}
  B -->|Yes| C["Accept guarded bookings"]
  B -->|No| D["Shed optional work and verify data"]
  D --> E{"Recovery checks pass?"}
  E -->|Yes| C
  E -->|No| F["Keep public browsing only"]
```

**A second domain.** A learning portal replicates recorded lessons globally while grading stays with a designated writer. Students may watch published lessons during an outage even if new grades must wait for safe ownership transfer.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
capacity = 700
for deferred in [0,150,250]:
    print(capacity-(450*2-deferred),end=" ")
```

Expected output

```text
-200 -50 50
```

A negative value is a shortfall in requests per second. The last case has 50 spare under the assumed mix. Lab 10 demonstrates data replay. List the application dependencies that a replica test alone cannot exercise.

## Design tradeoffs and production signals

Decide based on latency, residency, allowed data loss and restoration time. Avoid synchronized failure through shared control planes or account limits. Track regional user success, replication lag, paid capacity, and actual failover/failback outcomes. A region can be healthy for browsing and unavailable for writes.

## Practice

Does deploying one web server in a second region guarantee bookings can continue after the first region fails?

<details>
<summary>Worked answer</summary>

No. Check identity, data authority, networking, configuration, payment and available capacity. The second server is useful only if its critical dependencies and recovery path work.

</details>

## Interview scenario

Why might routing traffic closer to the customer increase checkout latency?

<details>
<summary>Worked answer</summary>

A nearby API may make several calls to a distant writer. Measure the end-to-end path and keep tightly coupled operations near their authority. Move public reads independently.

</details>

## What to remember

A region needs tested capacity, accessible dependencies and a known data recovery point before it can take over.

## Further reading and practice

[C# lab — postgres replication](../hands-on-labs/csharp/10-postgres-replication/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/design-principles/redundancy)
