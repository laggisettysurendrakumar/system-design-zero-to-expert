# Fault Tolerance

[Previous lesson](11-graceful-degradation.md) · [Module index](README.md) · [Next lesson](13-disaster-recovery.md)

**Before you start.** Calculate spare capacity after losing a worker.

**Learning objective.** Test whether redundant components can sustain peak demand after a shared failure.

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

## Decision walkthrough — Lose one zone

Three cinema zones each handle 500 requests per second. A normal load of 1,200 leaves 300 spare across the fleet. After one zone fails the two survivors are 200 short. To leave 10% of surviving capacity unused, admit at most 900 and defer 300. Confirm that routing, database connections and payment limits can support the surviving mix. Recover a zone with a small share of requests before restoring normal traffic.

```mermaid
flowchart TD
  A["Lose one zone"] --> B{"Surviving capacity adequate?"}
  B -->|Yes| C["Serve within tested limits"]
  B -->|No| D["Defer optional demand"]
  D --> E{"Core demand fits?"}
  E -->|Yes| C
  E -->|No| F["Apply admission control"]
```

**A second domain.** A call center has two offices but both depend on one telephony gateway. Adding more agents cannot help during a gateway outage. Identify shared dependencies and test the complete connection path.

## Try it yourself

Predict the result before running this small model. Save it as `demo.py` and run `python3 demo.py`.

```python
for zones in [3,2,1]:
    safe = zones*500*9//10
    print(max(0,1200-safe),end=" ")
```

Expected output

```text
0 300 750
```

These values show how much work must be removed to retain the chosen margin. Lab 03 verifies routing after a backend stops. A separate load test must establish sustainable throughput.

## Design tradeoffs and production signals

Design for realistic correlated failures and validate recovery and failback. Track health, redundant capacity, replication, and customer success after failure. Redundancy does not protect against a bad shared deployment; include isolation and rollback.

## Practice

Two instances run on the same host. What failure are they unlikely to tolerate?

<details>
<summary>Worked answer</summary>

Loss of the host or its shared networking/power can remove both. Process redundancy can help against an individual crash but does not provide host-level independence.

</details>

## Interview scenario

Why might three replicas on one host fail together?

<details>
<summary>Worked answer</summary>

Host power, storage or networking can be shared. Distribute replicas across the failure domain named in the requirement and verify that each depends on independent enough infrastructure.

</details>

## What to remember

Specify the failure to tolerate, calculate surviving capacity and test the shared dependencies.

## Further reading and practice

[C# lab — nginx load balancing](../hands-on-labs/csharp/03-nginx-load-balancing/README.md)

[Primary reading](https://learn.microsoft.com/en-us/azure/architecture/guide/design-principles/redundancy)
